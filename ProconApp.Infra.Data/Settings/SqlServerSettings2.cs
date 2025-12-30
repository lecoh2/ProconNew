using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProconApp.Infra.Data.Settings
{
    /// <summary>
    /// Classe para mapear / configurar o caminho da conexão 
    /// do banco de dados utilizado pelo EntityFramework
    /// </summary>
    public class SqlServerSettings2
    {
        public static string ConnectionString => "Data Source=APP-PREDIAL;Initial Catalog=ProconDCNEW;Integrated Security=SSPI;TrustServerCertificate=True;";


    }
}
