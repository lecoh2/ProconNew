using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Repositories
{
    public class LoginHistoryRepository : BaseRepository<LoginHistory, Guid>, ILoginHistoryRepository
    {
        public LoginHistoryRepository(SqlServerContext context) : base(context)
        {

        }
    }
}