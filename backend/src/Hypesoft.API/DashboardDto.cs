namespace Hypesoft.Application.UseCases.Dashboard.DTOs;

public record DashboardDto(int TotalProducts, decimal TotalStockValue, int LowStockCount);