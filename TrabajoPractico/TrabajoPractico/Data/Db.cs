using Microsoft.Data.SqlClient;

namespace TrabajoPractico.Data
{
    public class Db
    {
        private readonly string _cs;
        public Db(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("ClubesDb")
                  ?? throw new InvalidOperationException("Falta ConnectionStrings:ClubesDb");
        }

        public async Task<SqlConnection> OpenAsync()
        {
            var cn = new SqlConnection(_cs);
            await cn.OpenAsync();
            return cn;
        }
    }
}
