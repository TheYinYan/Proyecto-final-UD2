
using Proyecto_final_UD2.Models;
using System.Data;
using System.Data.SQLite;

namespace Proyecto_final_UD2.Database
{
    public class PrendaDb
    {
        public static void Insertar(Prenda prenda)
        {
            string sql = "INSERT INTO Prenda (Nombre, CategoriaId, TipoPrenda, Color, Temporada, Estilo, Descripcion, Icono) VALUES (@nombre, @categoriaId, @tipo, @color, @temporada, @estilo, @descripcion, @icono);";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", prenda.Nombre),
                new SQLiteParameter("@categoriaId", prenda.CategoriaId),
                new SQLiteParameter("@tipo", prenda.TipoPrenda),
                new SQLiteParameter("@color", prenda.Color),
                new SQLiteParameter("@temporada", prenda.Temporada),
                new SQLiteParameter("@estilo", prenda.Estilo),
                new SQLiteParameter("@descripcion", prenda.Descripcion),
                new SQLiteParameter("@icono", prenda.Icono));
        }

        public static void Actualizar(Prenda prenda)
        {
            string sql = "UPDATE Prenda SET Nombre = @nombre, CategoriaId = @categoriaId, TipoPrenda = @tipo, Color = @color, Temporada = @temporada, Estilo = @estilo, Descripcion = @descripcion, Icono = @icono WHERE Id = @id;";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", prenda.Nombre),
                new SQLiteParameter("@categoriaId", prenda.CategoriaId),
                new SQLiteParameter("@tipo", prenda.TipoPrenda),
                new SQLiteParameter("@color", prenda.Color),
                new SQLiteParameter("@temporada", prenda.Temporada),
                new SQLiteParameter("@estilo", prenda.Estilo),
                new SQLiteParameter("@descripcion", prenda.Descripcion),
                new SQLiteParameter("@icono", prenda.Icono),
                new SQLiteParameter("@id", prenda.Id));
        }

        public static void Eliminar(int id)
        {
            string sql = "DELETE FROM Prenda WHERE Id = @id;";

            Db.Ejecutar(sql,
                new SQLiteParameter("@id", id));
        }

        public static List<Prenda> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar(
                "SELECT * FROM Prenda ORDER BY Nombre;");

            List<Prenda> lista = new List<Prenda>();

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(DesdeFila(fila));
            }

            return lista;
        }

        private static Prenda DesdeFila(DataRow fila)
        {
            return new Prenda
            {
                Id = Convert.ToInt32(fila["Id"]),
                Nombre = fila["Nombre"].ToString()!,
                CategoriaId = Convert.ToInt32(fila["CategoriaId"]),
                TipoPrenda = fila["TipoPrenda"].ToString()!,
                Color = fila["Color"].ToString()!,
                Temporada = fila["Temporada"].ToString()!,
                Estilo = fila["Estilo"].ToString()!,
                Descripcion = fila["Descripcion"].ToString()!,
                Icono = fila["Icono"].ToString()!
            };
        }

        public static List<Prenda> ObtenerPorCategoria(int categoriaId)
        {
            List<Prenda> lista = new List<Prenda>();

            string sql = "SELECT * FROM Prenda WHERE CategoriaId = @CategoriaId ORDER BY Nombre";

            DataTable tabla = Db.Consultar(sql,
                new SQLiteParameter("@CategoriaId", categoriaId));

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(DesdeFila(fila));
            }

            return lista;
        }

        public static List<Prenda> Buscar(string texto, int? categoriaId = null)
        {
            List<Prenda> lista = new List<Prenda>();
            List<SQLiteParameter> parametros = new List<SQLiteParameter>();

            string sql = @"SELECT * FROM Prenda 
                           WHERE (Nombre LIKE @texto OR Color LIKE @texto OR TipoPrenda LIKE @texto)";

            parametros.Add(new SQLiteParameter("@texto", $"%{texto}%"));

            if (categoriaId != null)
            {
                sql += " AND CategoriaId = @categoriaId";
                parametros.Add(new SQLiteParameter("@categoriaId", categoriaId.Value));
            }

            sql += " ORDER BY Nombre;";

            DataTable tabla = Db.Consultar(sql, parametros.ToArray());

            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(DesdeFila(fila));
            }

            return lista;
        }
    }
}
