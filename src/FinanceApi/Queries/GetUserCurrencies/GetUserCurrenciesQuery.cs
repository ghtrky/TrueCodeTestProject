using FinanceApi.DTOs;
using MediatR;

namespace FinanceApi.Queries.GetUserCurrencies;

public record GetUserCurrenciesQuery(int UserId) : IRequest<List<CurrencyDto>>;
