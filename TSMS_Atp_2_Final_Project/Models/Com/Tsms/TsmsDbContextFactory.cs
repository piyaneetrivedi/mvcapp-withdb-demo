using System;

namespace TSMS_Atp_2_Final_Project.Models.Com.Tsms
{
    /// <summary>
    /// Creates a new TsmsDBContext with the configured connection string. Used by the exam controllers, whose actions
    /// open a short-lived context in a using block (as the old code did with new TsmsDBContext()).
    /// </summary>
    public class TsmsDbContextFactory
    {
        private readonly string connectionString;

        public TsmsDbContextFactory(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public TsmsDBContext Create()
        {
            return new TsmsDBContext(connectionString);
        }
    }
}
