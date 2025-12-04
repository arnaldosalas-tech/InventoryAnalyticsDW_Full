namespace InventoryAnalytics.Application.Interfaces;

public interface IEtlService
{
    Task RunFullProcessAsync();
}