# 📦 WebAPI .NET 9 + SQL Server + Dapper (Stored Procedures)

![.NET](https://img.shields.io/badge/.NET-9.0-blue?logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-red?logo=microsoftsqlserver)
![Dapper](https://img.shields.io/badge/Dapper-MicroORM-green)

---

## 📖 Descripción
Esta API REST está desarrollada en **.NET 9** con **SQL Server** como base de datos y **Dapper** para el acceso a datos mediante **Stored Procedures**.  
El objetivo es proporcionar una base escalable, modular y eficiente para el desarrollo de aplicaciones que requieran alta performance en la capa de datos.

---

## ✨ Características
- ✅ Framework: **.NET 9 Web API**
- ✅ Base de datos: **SQL Server**
- ✅ Acceso a datos con **Dapper** (SP)
- ✅ Patrón **UnitOfWork** para manejo de repositorios
- ✅ Arquitectura base y limpia


---

## 🛠️ Tecnologías utilizadas
- [.NET 9](https://dotnet.microsoft.com/)
- [Dapper](https://github.com/DapperLib/Dapper)
- SQL Server 2019+
- Swagger (para documentación automática)

---

## ⚡ Requisitos previos
- [SDK .NET 9](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/es-es/sql-server/sql-server-downloads)
- Visual Studio 2022 / VS Code
- Git

---

## 🔧 Instalación
1. **Clona este repositorio:**
   ```bash
   git clone https://github.com/lalvarezq2604/Test-App01.NET.git

2. **Publica proyecto Database:**
    ```publicar el proyecto database una unica vez, probar conexion.

3. **Cambiar la cadena de conexion:**
    ```Api - appsetting - development
       "ConnectionStrings": {
            "Default": "tu cadena de conexion"
        },

4. **Ejecuta el proyecto API:**
    ```Open browser => https://localhost:7041  
    swagger UI


