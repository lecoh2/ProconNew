using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;
using ProconApp.Infra.Data.Contexts;

namespace ProconApp.Infra.Data.Repositories
{
    public class GrupoSetoresRepository : BaseRepository<GrupoSetores, Guid>, IGrupoSeroresRepository
    {
        public GrupoSetoresRepository(SqlServerContext context) : base(context)
        {
        }
    }
}
