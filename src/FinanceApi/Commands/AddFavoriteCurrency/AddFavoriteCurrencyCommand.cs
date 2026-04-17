using MediatR;

namespace FinanceApi.Commands.AddFavoriteCurrency;

public record AddFavoriteCurrencyCommand(int UserId, int CurrencyId) : IRequest<bool>;
