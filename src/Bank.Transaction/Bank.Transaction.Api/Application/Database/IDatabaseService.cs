using Bank.Transaction.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Bank.Transaction.Api.Application.Database
{
    public interface IDatabaseService
    {
        DatabaseFacade Database { get; }
        DbSet<TransactionEntity> Transactions { get; set; }
        Task<bool> SaveAsync();
    }
}
