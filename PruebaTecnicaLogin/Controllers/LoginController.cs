using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Xml.Linq;

public class LoginController : Controller
{
    private readonly string connectionString;

    public LoginController(IConfiguration configuration)
    {
        connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public IActionResult Index(bool? expirado)
    {
        if(expirado == true)
        {
            ViewBag.Message = "Su sesion a expirado debido a inactividad por favor inicie sesion nuevamente";
        }
        return View();
    }

    [HttpPost]
    public IActionResult Index(string documentType, string documentNumber, string password)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT * FROM Users WHERE DocumentType=@type AND DocumentNumber=@number";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@type", documentType);
            cmd.Parameters.AddWithValue("@number", documentNumber);

            SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
            {
                reader.Close();
                ViewBag.Mensaje = "Credenciales Incorrectas";
                return View();
            }

            // 🔥 LEER TODO PRIMERO
            int id = (int)reader["Id"];
            string dbPassword = reader["Password"].ToString();
            int intentos = (int)reader["FailedAttempts"];
            bool bloqueado = (bool)reader["IsBlocked"];

            DateTime? blockedAt = reader["BlockedAt"] == DBNull.Value
                ? null
                : (DateTime?)reader["BlockedAt"];

            // 🔥 CERRAR READER AQUÍ (CLAVE)
            reader.Close();

            // 🔒 VALIDAR BLOQUEO
            if (bloqueado)
            {
                if (blockedAt != null)
                {
                    TimeSpan tiempoBloqueado = DateTime.Now - blockedAt.Value;

                    if (tiempoBloqueado.TotalSeconds >= 10) // prueba
                    {
                        // DESBLOQUEAR
                        string desbloquear = "UPDATE Users SET IsBlocked=0, FailedAttempts=0, BlockedAt=NULL WHERE Id=@id";
                        SqlCommand desbloqCmd = new SqlCommand(desbloquear, conn);
                        desbloqCmd.Parameters.AddWithValue("@id", id);
                        desbloqCmd.ExecuteNonQuery();

                        intentos = 0; // importante reset en memoria también
                        bloqueado = false;
                    }
                    else
                    {
                        return View("Locked");
                    }
                }
                else
                {
                    return View("Locked");
                }
            }

            // 🔑 VALIDAR PASSWORD
            if (dbPassword == password)
            {
                string reset = "UPDATE Users SET FailedAttempts=0 WHERE Id=@id";
                SqlCommand resetCmd = new SqlCommand(reset, conn);
                resetCmd.Parameters.AddWithValue("@id", id);
                resetCmd.ExecuteNonQuery();

                HttpContext.Session.SetString("Usuario", documentNumber);
                return RedirectToAction("Perfil", "Home");
            }
            else
            {
                intentos++;

                string update = "UPDATE Users SET FailedAttempts=@intentos WHERE Id=@id";
                SqlCommand updateCmd = new SqlCommand(update, conn);
                updateCmd.Parameters.AddWithValue("@intentos", intentos);
                updateCmd.Parameters.AddWithValue("@id", id);
                updateCmd.ExecuteNonQuery();

                if (intentos >= 5)
                {
                    string block = "UPDATE Users SET IsBlocked=1, BlockedAt=GETDATE() WHERE Id=@id";
                    SqlCommand blockCmd = new SqlCommand(block, conn);
                    blockCmd.Parameters.AddWithValue("@id", id);
                    blockCmd.ExecuteNonQuery();

                    return View("Locked");
                }
                else if (intentos == 4)
                {
                    ViewBag.Mensaje = "Último intento antes de bloqueo";
                }
                else
                {
                    ViewBag.Mensaje = "Credenciales Incorrectas";
                }

                return View();
            }
        }
    }

    public IActionResult TestConnection()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
            }

            return Content("CONEXION OK");
        }
        catch (Exception ex)
        {
            return Content("ERROR: " + ex.Message);
        }
    }

    
}