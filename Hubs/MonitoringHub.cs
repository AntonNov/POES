using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VoltageRegulatorApp.Hubs;

[Authorize(Roles = "Admin,User")]
public class MonitoringHub : Hub
{
    private const string SelectedRegulatorKey = "selected-regulator";

    public static string GroupFor(string regulatorName) => "reg:" + regulatorName;

    /// <summary>Клиент выбирает, за каким стабилизатором наблюдать; по нему формируется группа.</summary>
    public async Task Select(string regulatorName)
    {
        if (Context.Items.TryGetValue(SelectedRegulatorKey, out var previous) && previous is string prev && prev.Length > 0)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupFor(prev));
        }

        Context.Items[SelectedRegulatorKey] = regulatorName;

        if (!string.IsNullOrWhiteSpace(regulatorName))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, GroupFor(regulatorName));
        }
    }
}
