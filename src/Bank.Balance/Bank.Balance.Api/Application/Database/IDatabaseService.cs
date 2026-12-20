using Bank.Balance.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Bank.Balance.Api.Application.Database
{
    public interface IDatabaseService
    {
        DbSet<BalanceEntity> Balances { get; set; }
        Task<bool> SaveAsync();
    }
}
