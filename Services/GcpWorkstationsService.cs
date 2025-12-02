using Google.Cloud.Workstations.V1;
using Google.LongRunning;
using Microsoft.Extensions.Configuration;

namespace GcpWorkstations.Api.Services;

public class WorkstationDto
{
    public string Name { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string State { get; set; } = "";
    public string Host { get; set; } = "";
    public string CreateTime { get; set; } = "";
    public string UpdateTime { get; set; } = "";
    public string Region { get; set; } = "";
    public string Cluster { get; set; } = "";
    public string Config { get; set; } = "";
}

public class GcpWorkstationsService
{
    private readonly string _projectId;
    private readonly string _region;

    public GcpWorkstationsService(IConfiguration configuration)
    {
        _projectId = configuration["Gcp:ProjectId"]
                     ?? throw new InvalidOperationException("Gcp:ProjectId missing in config.");
        _region = configuration["Gcp:Region"] ?? "us-central1";
    }

    private Task<WorkstationsClient> CreateClientAsync()
        => WorkstationsClient.CreateAsync(); // ADC: user-ul logat cu gcloud

    public async Task<IReadOnlyList<WorkstationDto>> ListWorkstationsAsync()
    {
        var client = await CreateClientAsync();

        var result = new List<WorkstationDto>();

        // Location: us-central1 (din config)
        string locationParent = $"projects/{_projectId}/locations/{_region}";

        var clusters = client.ListWorkstationClustersAsync(locationParent);
        await foreach (WorkstationCluster cluster in clusters)
        {
            var configs = client.ListWorkstationConfigsAsync(cluster.Name);
            await foreach (WorkstationConfig config in configs)
            {
                var usable = client.ListUsableWorkstationsAsync(config.Name);
                await foreach (Workstation ws in usable)
                {
                    result.Add(new WorkstationDto
                    {
                        Name        = ws.Name,
                        DisplayName = ws.DisplayName,
                        State       = ws.State.ToString(),
                        Host        = ws.Host ?? "",
                        CreateTime  = ws.CreateTime?.ToDateTime().ToString("O") ?? "",
                        UpdateTime  = ws.UpdateTime?.ToDateTime().ToString("O") ?? "",
                        Region      = _region,
                        Cluster     = cluster.Name,
                        Config      = config.Name
                    });
                }
            }
        }

        return result;
    }

    // === Start workstation ===
    public async Task StartWorkstationAsync(string name)
    {
        var client = await CreateClientAsync();

        // name = projects/.../locations/.../workstationClusters/.../workstationConfigs/.../workstations/...
        Operation<Workstation, OperationMetadata> op =
            await client.StartWorkstationAsync(name);

        await op.PollUntilCompletedAsync();
    }

    // === Stop workstation ===
    public async Task StopWorkstationAsync(string name)
    {
        var client = await CreateClientAsync();

        Operation<Workstation, OperationMetadata> op =
            await client.StopWorkstationAsync(name);

        await op.PollUntilCompletedAsync();
    }
}
