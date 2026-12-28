using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.SqlServer;

namespace TSMS_Atp_2_Final_Project.Models.Com.Tsms
{
    /// <summary>
    /// Code-based Entity Framework 6 configuration. It replaces the &lt;entityFramework&gt; section of Web.config,
    /// which is not read on ASP.NET Core.
    /// </summary>
    public class TsmsDbConfiguration : DbConfiguration
    {
        public TsmsDbConfiguration()
        {
            SetDefaultConnectionFactory(new LocalDbConnectionFactory("mssqllocaldb"));
            SetProviderServices("System.Data.SqlClient", SqlProviderServices.Instance);
        }
    }
}
