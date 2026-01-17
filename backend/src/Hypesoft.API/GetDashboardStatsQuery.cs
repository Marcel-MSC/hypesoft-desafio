using Hypesoft.Application.UseCases.Dashboard.DTOs;
using MediatR;

namespace Hypesoft.Application.UseCases.Dashboard.Queries.GetDashboardStats;

public record GetDashboardStatsQuery : IRequest<DashboardDto>;