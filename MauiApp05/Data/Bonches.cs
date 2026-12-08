using Dapper;
using MauiApp05.Models;
using Microsoft.Data.Sqlite;

namespace MauiApp05.Data
{
    public class Bonches
    {
        private SqliteConnection conexion;

        public Bonches(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd
            );

            string cadenaConexion = $"Data Source={rutaBdd}";
            conexion = new SqliteConnection(cadenaConexion);
            conexion.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Bonches (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            CajaId INTEGER NOT NULL,
                            VariedadId INTEGER NOT NULL,
                            Bloque TEXT NOT NULL,
                            Cosechador TEXT NOT NULL,
                            Tallos INTEGER NOT NULL,
                            LongitudCm REAL NOT NULL,
                            Rechazado INTEGER NOT NULL,
                            CausaRechazo TEXT NOT NULL
                        );";
            conexion.Execute(sql);
        }

        public Bonche Insertar(Bonche bonche)
        {
            string sql = @"INSERT INTO Bonches (CajaId, VariedadId, Bloque, Cosechador, Tallos, LongitudCm, Rechazado, CausaRechazo)
                           VALUES (@CajaId, @VariedadId, @Bloque, @Cosechador, @Tallos, @LongitudCm, @Rechazado, @CausaRechazo);
                           SELECT last_insert_rowid();";

            int nuevoId = conexion.ExecuteScalar<int>(sql, bonche);
            bonche.Id = nuevoId;
            return bonche;
        }

        public List<Bonche> LeerPorCajaId(int cajaId)
        {
            string sql = @"SELECT * FROM Bonches WHERE CajaId = @CajaId;";
            return conexion.Query<Bonche>(sql, new { CajaId = cajaId }).AsList();
        }

        public List<Bonche> LeerRechazados()
        {
            string sql = @"SELECT * FROM Bonches WHERE Rechazado = 1;";
            return conexion.Query<Bonche>(sql).AsList();
        }

        public int ContarAceptadosPorCaja(int cajaId, int excluirBoncheId = 0)
        {
            string sql = @"SELECT COUNT(*) FROM Bonches
                           WHERE CajaId = @CajaId AND Rechazado = 0 AND Id != @ExcluirId;";
            return conexion.ExecuteScalar<int>(sql, new { CajaId = cajaId, ExcluirId = excluirBoncheId });
        }

        public Bonche LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Bonches WHERE Id = @Id;";
            return conexion.QueryFirstOrDefault<Bonche>(sql, new { Id = id });
        }

        public bool Actualizar(Bonche bonche)
        {
            string sql = @"UPDATE Bonches
                           SET CajaId = @CajaId,
                               VariedadId = @VariedadId,
                               Bloque = @Bloque,
                               Cosechador = @Cosechador,
                               Tallos = @Tallos,
                               LongitudCm = @LongitudCm,
                               Rechazado = @Rechazado,
                               CausaRechazo = @CausaRechazo
                           WHERE Id = @Id;";

            return conexion.Execute(sql, bonche) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Bonches WHERE Id = @Id;";
            return conexion.Execute(sql, new { Id = id }) > 0;
        }

        public bool EliminarPorCajaId(int cajaId)
        {
            string sql = @"DELETE FROM Bonches WHERE CajaId = @CajaId;";
            return conexion.Execute(sql, new { CajaId = cajaId }) > 0;
        }
    }
}
