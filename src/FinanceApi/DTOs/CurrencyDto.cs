namespace FinanceApi.DTOs;

public record CurrencyDto(int Id, string Name, string ExternalId, decimal Rate);
