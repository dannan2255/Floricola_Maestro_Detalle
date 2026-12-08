using Dapper;
using MauiApp05.Models;
using Microsoft.Data.Sqlite;

namespace MauiApp05.Data
{
    public class Cajas
    {
        private SqliteConnection conexion;

        public Cajas(string nombreBdd)
        {
            string rutaBdd = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                nombreBdd
            );

            string cadenaConexion = $"Data Source={rutaBdd}";
            conexion = new SqliteConnection(cadenaConexion);
            conexion.Open();

            string sql = @"CREATE TABLE IF NOT EXISTS Cajas (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Cliente TEXT NOT NULL,
                            TipoCaja TEXT NOT NULL,
                            CodigoEtiqueta TEXT NOT NULL,
                            Estado TEXT NOT NULL,
                            FechaCierre TEXT NOT NULL,
                            MotivoReapertura TEXT NOT NULL
                        );";
            conexion.Execute(sql);
        }

        public Caja Insertar(Caja caja)
        {
            string sql = @"INSERT INTO Cajas (Cliente, TipoCaja, CodigoEtiqueta, Estado, FechaCierre, MotivoReapertura)
                           VALUES (@Cliente, @TipoCaja, @CodigoEtiqueta, @Estado, @FechaCierre, @MotivoReapertura);
                           SELECT last_insert_rowid();";

            int nuevoId = conexion.ExecuteScalar<int>(sql, caja);
            caja.Id = nuevoId;
            return caja;
        }

        public List<Caja> Leer()
        {
            string sql = @"SELECT * FROM Cajas ORDER BY Id DESC;";
            return conexion.Query<Caja>(sql).AsList();
        }

        public Caja? LeerPorId(int id)
        {
            string sql = @"SELECT * FROM Cajas WHERE Id = @Id;";
            return conexion.QueryFirstOrDefault<Caja>(sql, new { Id = id });
        }

        public bool Actualizar(Caja caja)
        {
            string sql = @"UPDATE Cajas
                           SET Cliente = @Cliente,
                               TipoCaja = @TipoCaja,
                               CodigoEtiqueta = @CodigoEtiqueta,
                               Estado = @Estado,
                               FechaCierre = @FechaCierre,
                               MotivoReapertura = @MotivoReapertura
                           WHERE Id = @Id;";

            return conexion.Execute(sql, caja) > 0;
        }

        public bool Eliminar(int id)
        {
            string sql = @"DELETE FROM Cajas WHERE Id = @Id;";
            return conexion.Execute(sql, new { Id = id }) > 0;
        }
    }
}
