namespace CommonDataAccess
{
    public static class DataSettings
    {
        public static string ConnectionString(string DatabaseName)
        {
            return $"Server = .; Database = {DatabaseName}; Username = sa; Password = sa123456";
        }
    }
}
