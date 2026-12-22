using Bank.Balance.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Bank.Balance.Api.Application.Database
{
    public interface IDatabaseService
    {
        DatabaseFacade Database { get; }
        DbSet<BalanceEntity> Balances { get; set; }
        Task<bool> SaveAsync();
    }
}
