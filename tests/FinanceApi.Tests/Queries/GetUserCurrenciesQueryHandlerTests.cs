using Data.DbEntities;
using Data.DbRepositories.Interfaces;
using FinanceApi.Queries.GetUserCurrencies;
using Moq;

namespace FinanceService.Tests.Queries;

public class GetUserCurrenciesQueryHandlerTests
{
    private readonly Mock<ICurrencyRepository> _currencyRepositoryMock;
    private readonly GetUserCurrenciesQueryHandler _handler;

    public GetUserCurrenciesQueryHandlerTests()
    {
        _currencyRepositoryMock = new Mock<ICurrencyRepository>();

        _handler = new GetUserCurrenciesQueryHandler(_currencyRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_UserWithFavorites_ReturnsCurrencies()
    {
        var currencies = new List<Currency>
        {
            new() { Id = 10, Name = "Доллар США", ExternalId = "11111", Rate = 90.5m },
            new() { Id = 20, Name = "Евро",       ExternalId = "22222", Rate = 99.2m }
        };

        _currencyRepositoryMock
            .Setup(r => r.GetByUserIdAsync(1, default))
            .ReturnsAsync(currencies);

        var result = await _handler.Handle(new GetUserCurrenciesQuery(1), default);

        Assert.Equal(2, result.Count);
        Assert.Contains(result, c => c.ExternalId == "11111" && c.Rate == 90.5m);
        Assert.Contains(result, c => c.ExternalId == "22222" && c.Rate == 99.2m);
    }

    [Fact]
    public async Task Handle_UserWithNoFavorites_ReturnsEmptyList()
    {
        _currencyRepositoryMock
            .Setup(r => r.GetByUserIdAsync(42, default))
            .ReturnsAsync(new List<Currency>());

        var result = await _handler.Handle(new GetUserCurrenciesQuery(42), default);

        Assert.Empty(result);
        _currencyRepositoryMock.Verify(r => r.GetByUserIdAsync(42, default), Times.Once);
    }
}
