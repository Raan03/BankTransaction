using Bank.Transfer.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Bank.Transfer.Api.Application.Database
{
    public interface IDatabaseService
    {
        DatabaseFacade Database { get; }
        DbSet<TransferEntity> Transfers { get; set; }
        Task<bool> SaveAsync();
    }
}
