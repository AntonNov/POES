using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VoltageRegulatorApp.Hubs;

/// <summary>
/// Канал оповещений об изменениях справочника: после создания, редактирования или
/// удаления стабилизатора все открытые страницы получают событие и обновляют данные
/// без ручной перезагрузки.
/// </summary>
[Authorize(Roles = "Admin,User")]
public class RegulatorsHub : Hub
{
}
