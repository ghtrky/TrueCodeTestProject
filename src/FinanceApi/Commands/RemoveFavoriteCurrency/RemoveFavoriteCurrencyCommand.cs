using MediatR;

namespace FinanceApi.Commands.RemoveFavoriteCurrency;

public record RemoveFavoriteCurrencyCommand(int UserId, int CurrencyId) : IRequest<bool>;
