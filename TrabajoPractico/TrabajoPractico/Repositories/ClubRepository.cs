using Microsoft.Data.SqlClient;
using TrabajoPractico.Data;
using TrabajoPractico.Models;

namespace TrabajoPractico.Repositories
{
    public class ClubRepository
    {
        private readonly Db _db;
        public ClubRepository(Db db) => _db = db;

        public async Task<List<Club>> GetAllAsync()
        {
            using var cn = await _db.OpenAsync();
            using var cmd = new SqlCommand(
                @"SELECT ClubId, Nombre, CantidadSocios, CantidadTitulos,
                         FechaFundacion, UbicacionEstadio, NombreEstadio
                  FROM dbo.Club", cn);

            using var rd = await cmd.ExecuteReaderAsync();
            var list = new List<Club>();
            while (await rd.ReadAsync())
            {
                list.Add(new Club
                {
                    ClubId = rd.GetInt32(0),
                    Nombre = rd.GetString(1),
                    CantidadSocios = rd.GetInt32(2),
                    CantidadTitulos = rd.GetInt32(3),
                    FechaFundacion = rd.GetDateTime(4),
                    UbicacionEstadio = rd.IsDBNull(5) ? null : rd.GetString(5),
                    NombreEstadio = rd.IsDBNull(6) ? null : rd.GetString(6),
                });
            }
            return list;
        }

        public async Task<Club?> GetByIdAsync(int id)
        {
            using var cn = await _db.OpenAsync();
            using var cmd = new SqlCommand(
                @"SELECT ClubId, Nombre, CantidadSocios, CantidadTitulos,
                         FechaFundacion, UbicacionEstadio, NombreEstadio
                  FROM dbo.Club
                  WHERE ClubId = @id", cn);
            cmd.Parameters.AddWithValue("@id", id);

            using var rd = await cmd.ExecuteReaderAsync();
            if (!await rd.ReadAsync()) return null;

            return new Club
            {
                ClubId = rd.GetInt32(0),
                Nombre = rd.GetString(1),
                CantidadSocios = rd.GetInt32(2),
                CantidadTitulos = rd.GetInt32(3),
                FechaFundacion = rd.GetDateTime(4),
                UbicacionEstadio = rd.IsDBNull(5) ? null : rd.GetString(5),
                NombreEstadio = rd.IsDBNull(6) ? null : rd.GetString(6),
            };
        }
    }
}
