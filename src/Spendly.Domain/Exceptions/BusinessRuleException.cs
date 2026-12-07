namespace Spendly.Domain.Exceptions;

public class BusinessRuleException(string message) : DomainException(message);
