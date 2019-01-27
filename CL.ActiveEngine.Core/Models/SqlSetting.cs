namespace CL.ActiveEngine.Core.Factory
{
    public class SqlSetting : IDbSetting
    {
        public string ServerName { get; set; }
        public string DataBaseName { get; set; }
        public short? IntegratedSecurity { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ConnectionName()
        {
            if (IntegratedSecurity == 1) //Mean no need to user name or password
                                         //Concat the connection name for sql
                return $"Server={ServerName};Database={DataBaseName};Trusted_Connection=True;MultipleActiveResultSets=true";

            return $"Server={ServerName};Database={DataBaseName};User Id={UserName};Password={Password}; MultipleActiveResultSets=true";
        }
    }
}
