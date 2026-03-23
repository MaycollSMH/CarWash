# CarWash Middleware API (api-carwash)

API de middleware para el sistema de CarWash (CIT). Construida con ASP.NET Core siguiendo una arquitectura en capas que separa el acceso a datos, la lógica de negocio y la exposición de endpoints mediante una interfaz RESTful.

## Arquitectura por capas

```
api-carwash.sln
├── api-carwash/                 # Capa de Presentación (Web API)
│   ├── Controllers/             # Controladores (Auth, Users, WashPrograms, etc.)
│   ├── Common/                  # DTOs, Filtros y Atributos (ApiKey, JWT)
│   ├── Data/                    # DbContext y configuraciones de EF Core
│   ├── Middlewares/             # Gestión de excepciones y logs
│   ├── Models/                  # Entidades de base de datos
│   ├── Repositories/            # Capa de Acceso a Datos (Interfaces e Impl.)
│   ├── Services/                # Capa de Lógica de Negocio (Interfaces e Impl.)
│   ├── Scripts/                 # Scripts de base de datos y migraciones
│   └── Program.cs               # Punto de entrada y configuración de DI
└── api-carwash.Tests/           # Capa de Pruebas Unitarias e Integración
    ├── Controllers/             # Tests de Controladores (Mocking Services)
    ├── Services/                # Tests de Lógica (Mocking Repositories)
    └── Repositories/            # Tests de Persistencia (In-Memory Database)
```

## Módulos del Sistema

### 🔐 Autenticación y Seguridad (Auth)
- **JWT + Roles**: Implementación de tokens de portador con roles (Admin, Usuario).
- **API Key**: Todas las rutas están protegidas por `X-Api-Key` para seguridad entre servicios.
- **Endpoints**: Login (Username/Email), Registro, Gestión de Tokens.

### 👥 Gestión de Usuarios (Users)
- CRUD completo de usuarios administrativos y operativos.
- Asignación de roles y estados de actividad.

### 🚿 Programas de Lavado (WashPrograms)
- Gestión de catálogos de lavado (Nombres, Precios, Monedas).
- Validación de códigos de programa únicos (`ProgramId`).

### 💰 Transacciones y Webhooks (Transactions/Awoara)
- Recepción de eventos de lavado vía **Webhook (Awoara)**.
- Validación de firmas para integridad de datos.
- Registro histórico de transacciones procesadas con filtros por máquina y fecha.

### 🧾 Facturación (Invoices/YaloCobro)
- Integración con **Yalo Cobro** para generación automática de facturas.
- Sistema de reintentos para facturas fallidas.
- Registro de auditoría y logs de reintentos.

## 🛠️ Configuración y Ejecución

1. **Base de Datos**: Configurar la cadena de conexión `DefaultConnection` en `appsettings.json`.
2. **Seguridad**:
   - `Jwt:Key`: Clave secreta para la firma de tokens.
   - `ApiSettings:ApiKey`: Clave para la autenticación global de la API.
3. **Restaurar y Ejecutar**:
   ```bash
   dotnet restore
   dotnet run --project api-carwash
   ```
4. **Documentación Interactiva**: Swagger UI disponible en `/swagger` con descripciones enriquecidas y ejemplos.

## 🧪 Pruebas Unitarias (xUnit)

El proyecto cuenta con una suite completa de más de **75 pruebas** que garantizan la estabilidad del sistema:
- **Frameworks**: xUnit, Moq, FluentAssertions.
- **Ejecución**:
  ```bash
  dotnet test
  ```

## 🎯 Estándar de Respuestas (ApiResponse)

La API utiliza un contrato uniforme para todas las respuestas:

```json
{
  "success": true,
  "message": "Operación completada",
  "data": { ... },
  "error": null
}
```

## Próximos Pasos
- Implementar auditoría fina (Audit Logs) para cambios en usuarios.
- Optimizar el motor de reintentos de facturación con colas asíncronas.
- Refinar roles y permisos dinámicos (RBAC).

---
© 2026 CIT - CarWash Middleware System.
