# 🔐 Prueba Técnica - Login ASP.NET MVC

Este proyecto corresponde a una prueba técnica que implementa un sistema de autenticación básico utilizando ASP.NET MVC, conexión a base de datos SQL Server y validación de credenciales.

---

## 🚀 Tecnologías utilizadas

* ASP.NET MVC (.NET)
* C#
* SQL Server
* ADO.NET (SqlConnection, SqlCommand)
* Bootstrap (para estilos UI)

---

## 📌 Funcionalidades

* Inicio de sesión mediante:

  * Tipo de documento
  * Número de documento
  * Contraseña
* Validación de usuario contra base de datos
* Manejo de sesiones
* Mensajes de error usando `ViewBag`
* Interfaz básica con Bootstrap
* Redirección al Home después de login exitoso

---

## 🗄️ Estructura de la Base de Datos

Tabla principal: `Users`

| Campo          | Tipo          |
| -------------- | ------------- |
| Id             | INT (PK)      |
| DocumentType   | NVARCHAR(10)  |
| DocumentNumber | NVARCHAR(20)  |
| Password       | NVARCHAR(100) |

---

## ⚙️ Configuración

1. Clonar el repositorio:

```bash
git clone https://github.com/TU-USUARIO/PruebaTecnicaLogin.git
```

2. Configurar la cadena de conexión en:
   `appsettings.json` o directamente en el controlador:

```csharp
string connectionString = "TU_CADENA_SQL_SERVER";
```

3. Crear la base de datos y tabla `Users`

4. Ejecutar el proyecto desde Visual Studio

---

## 🔑 Ejemplo de Login

* Tipo de documento: CC
* Número: 123456
* Contraseña: 123456

*(Debe existir previamente en la base de datos)*

---

## 📷 Interfaz

* Pantalla de login simple
* Botón de acceso
* Mensajes de alerta visual
* Diseño responsive con Bootstrap

---

## 📦 Repositorio

🔗 https://github.com/KEPLERMH/PruebaTecnicaLogin

---

## 🧠 Notas

* Este proyecto fue desarrollado como parte de una prueba técnica
* Se priorizó funcionalidad sobre arquitectura avanzada
* Puede mejorarse con:

  * Entity Framework
  * Encriptación de contraseñas
  * Manejo de errores más robusto
  * Arquitectura por capas

---

## 👨‍💻 Autor

Desarrollado por: KEPLERMATOSH
