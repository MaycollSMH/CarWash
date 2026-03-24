using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CarWash.Api.Common.Filters;

/// <summary>
/// Customizes Swagger documentation tags with rich HTML descriptions.
/// </summary>
public class TagDescriptionsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        swaggerDoc.Tags = new List<OpenApiTag>
        {
            new()
            {
                Name = "Auth",
                Description = @"
<div style='background: linear-gradient(135deg, #4A90E2 0%, #7B68EE 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>🔑 Autenticación y Seguridad</h3>
</div>
<p><strong>Endpoints para el control de acceso y generación de tokens JWT.</strong></p>
<p>👤 Registro de nuevos usuarios<br/>
🔐 Inicio de sesión flexible (Username o Email)<br/>
🎫 Generación de tokens de acceso Bearer</p>"
            },
            new()
            {
                Name = "Users",
                Description = @"
<div style='background: linear-gradient(135deg, #00B09B 0%, #96C93D 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>👥 Gestión de Usuarios (RBAC)</h3>
</div>
<p><strong>Administración centralizada de usuarios y roles del sistema.</strong></p>
<p>📋 Listado completo con información de roles<br/>
🏗️ Creación y edición con encriptación de seguridad<br/>
🛡️ Control de acceso basado en roles (Admin)<br/>
⚙️ Activación/Inactivación de cuentas</p>"
            },
            new()
            {
                Name = "WashPrograms",
                Description = @"
<div style='background: linear-gradient(135deg, #ff7e5f 0%, #feb47b 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>🧼 Programas de Lavado</h3>
</div>
<p><strong>Configuración de los diferentes servicios y precios ofrecidos.</strong></p>
<p>✅ CRUD completo de programas<br/>
💰 Gestión de precios y monedas<br/>
🏷️ Identificadores únicos por programa (PRG-XX)<br/>
🔄 Sincronización con la lógica de negocio</p>"
            },
            new()
            {
                Name = "Transactions",
                Description = @"
<div style='background: linear-gradient(135deg, #2E8B57 0%, #66CDAA 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>📊 Transacciones de Máquina</h3>
</div>
<p><strong>Monitoreo de pagos recibidos desde las máquinas AWOARA.</strong></p>
<p>🔎 Seguimiento por ID de transacción<br/>
🕒 Historial cronológico de eventos<br/>
🔗 Vinculación con eventos de Webhook<br/>
📈 Consulta paginada para reportería</p>"
            },
            new()
            {
                Name = "Invoices",
                Description = @"
<div style='background: linear-gradient(135deg, #DC143C 0%, #FF6B6B 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>🧾 Gestión de Facturación</h3>
</div>
<p><strong>Control de factas emitidas vía Yalo Cobro.</strong></p>
<p>📄 Listado de facturas generadas<br/>
🔁 Reintento manual de facturas fallidas<br/>
🕒 Bitácora de intentos de envío<br/>
✅ Validación de estados de facturación</p>"
            },
            new()
            {
                Name = "Webhook",
                Description = @"
<div style='background: linear-gradient(135deg, #8B0000 0%, #CD5C5C 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>🔌 Receptor de Webhooks</h3>
</div>
<p><strong>Punto de entrada para notificaciones externas en tiempo real.</strong></p>
<p>📥 Recepción de eventos de AWOARA<br/>
🛡️ Validación de firma de seguridad<br/>
⚙️ Procesamiento asíncrono de eventos</p>"
            },
            new()
            {
                Name = "Roles",
                Description = @"
<div style='background: linear-gradient(135deg, #FFB75E 0%, #ED8F03 100%); padding: 15px; border-radius: 8px; color: white; margin-bottom: 10px;'>
    <h3 style='margin: 0; display: flex; align-items: center;'>🎭 Gestión de Roles</h3>
</div>
<p><strong>Administración de los diferentes roles del sistema.</strong></p>
<p>📋 Listado de roles disponibles<br/>
🏗️ Creación y asociación manual (IDs)<br/>
📝 Edición y eliminación</p>"
            }
        };
    }
}
