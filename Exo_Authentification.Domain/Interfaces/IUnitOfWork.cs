using System;
using System.Collections.Generic;
using System.Text;

namespace Exo_Authentification.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
