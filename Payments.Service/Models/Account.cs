namespace Payments.Service.Models;

public class Account
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class CreateAccountRequest
{
    public Guid UserId { get; set; }
}

public class TopUpRequest
{
    public Guid UserId { get; set; }
    public decimal Amount { get; set; }
}

public class AccountResponse
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}