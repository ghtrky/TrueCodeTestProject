using Data.DbRepositories.Interfaces;
using FinanceApi.DTOs;
using MediatR;

namespace FinanceApi.Queries.GetUserCurrencies;

public class GetUserCurrenciesQueryHandler : IRequestHandler<GetUserCurrenciesQuery, List<CurrencyDto>>
{
    private readonly ICurrencyRepository _currencyRepository;

    public GetUserCurrenciesQueryHandler(ICurrencyRepository currencyRepository)
    {
        _currencyRepository = currencyRepository;
    }

    public async Task<List<CurrencyDto>> Handle(GetUserCurrenciesQuery request, CancellationToken cancellationToken)
    {
        var currencies = await _currencyRepository.GetByUserIdAsync(request.UserId, cancellationToken);

        return currencies
            .Select(c => new CurrencyDto(c.Id, c.Name, c.ExternalId, c.Rate))
            .ToList();
    }
}
