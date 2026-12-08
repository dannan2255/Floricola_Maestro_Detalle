using Dapper;
using MauiApp05.Models;
using Microsoft.Data.Sqlite;

namespace MauiApp05.Data
{
    public class Variedades
    {
        private SqliteConnection conexion;

        public Variedades(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd
            );

            string cadenaConexion = $"Data Source={rutaBdd}";
            conexion = new SqliteConnection(cadenaConexion);
            conexion.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Variedades (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Color TEXT NOT NULL,
                            LongitudMinCm REAL NOT NULL,
                            LongitudMaxCm REAL NOT NULL
                        );";
            conexion.Execute(sql);

            int total = conexion.ExecuteScalar<int>("SELECT COUNT(*) FROM Variedades;");
            if (total == 0)
            {
                Insertar(new Variedad { Nombre = "Freedom", Color = "Rojo", LongitudMinCm = 40, LongitudMaxCm = 90 });
                Insertar(new Variedad { Nombre = "Mondial", Color = "Blanco", LongitudMinCm = 50, LongitudMaxCm = 90 });
                Insertar(new Variedad { Nombre = "Explorer", Color = "Rojo Oscuro", LongitudMinCm = 50, LongitudMaxCm = 90 });
                Insertar(new Variedad { Nombre = "Vendela", Color = "Crema", LongitudMinCm = 40, LongitudMaxCm = 70 });
                Insertar(new Variedad { Nombre = "Pink Floyd", Color = "Rosado", LongitudMinCm = 50, LongitudMaxCm = 80 });
                Insertar(new Variedad { Nombre = "Violeta", Color = "Violeta", LongitudMinCm = 50, LongitudMaxCm = 90 });
                Insertar(new Variedad { Nombre = "Clavel", Color = "Naranja", LongitudMinCm = 50, LongitudMaxCm = 80 });
            }
        }

        public Variedad Insertar(Variedad variedad)
        {
            string sql = @"INSERT INTO Variedades (Nombre, Color, LongitudMinCm, LongitudMaxCm)
                           VALUES (@Nombre, @Color, @LongitudMinCm, @LongitudMaxCm);
                           SELECT last_insert_rowid();";

            int nuevoId = conexion.ExecuteScalar<int>(sql, variedad);
            variedad.Id = nuevoId;
            return variedad;
        }

        public List<Variedad> Leer()
        {
            string sql = @"SELECT * FROM Variedades ORDER BY Nombre;";
            return conexion.Query<Variedad>(sql).AsList();
        }

        public Variedad? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Variedades WHERE Id = @Id;";
            return conexion.QueryFirstOrDefault<Variedad>(sql, new { Id = id });
        }

        public bool Actualizar(Variedad variedad)
        {
            string sql = @"UPDATE Variedades
                           SET Nombre = @Nombre,
                               Color = @Color,
                               LongitudMinCm = @LongitudMinCm,
                               LongitudMaxCm = @LongitudMaxCm
                           WHERE Id = @Id;";

            return conexion.Execute(sql, variedad) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Variedades WHERE Id = @Id;";
            return conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
