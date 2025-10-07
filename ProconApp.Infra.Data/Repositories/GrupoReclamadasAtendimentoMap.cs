using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProconApp.Domain.Contracts.Repositories;
using ProconApp.Domain.Models.Entities;

namespace ProconApp.Infra.Data.Repositories
{
    public class GrupoReclamadasAtendimentoMap : BaseRepository<GrupoReclamadasAtendimento, Guid>, IGrupoReclamadasAtendiemntoRepository
    {
    }
}
