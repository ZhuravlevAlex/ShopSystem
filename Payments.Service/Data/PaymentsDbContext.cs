using Microsoft.EntityFrameworkCore;
using Payments.Service.Models;

namespace Payments.Service.Data;

public class PaymentsDbContext : DbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options) { }

    public DbSet<Account> Accounts { get; set; }
}