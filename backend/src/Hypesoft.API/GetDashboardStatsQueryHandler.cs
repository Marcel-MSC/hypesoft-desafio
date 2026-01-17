using Hypesoft.Application.UseCases.Dashboard.DTOs;
using Hypesoft.Domain.Interfaces;
using MediatR;

namespace Hypesoft.Application.UseCases.Dashboard.Queries.GetDashboardStats;

public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, DashboardDto>
{
    private readonly IProductRepository _productRepository;

    public GetDashboardStatsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<DashboardDto> Handle(GetDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllAsync(cancellationToken);
        var productList = products.ToList();

        var totalProducts = productList.Count;
        var totalStockValue = productList.Sum(p => p.Price * p.StockQuantity);
        var lowStockCount = productList.Count(p => p.StockQuantity < 10);

        return new DashboardDto(totalProducts, totalStockValue, lowStockCount);
    }
}