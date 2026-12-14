using Proyecto_final_UD2.Models;
using System.Data;
using System.Data.SQLite;

namespace Proyecto_final_UD2.Database
{
    public class CategoriaDb
    {
        public static void Insertar(Categoria categoria)
        {
            string sql = "INSERT INTO Categoria (Nombre, Descripcion, Icono) VALUES (@nombre, @descripcion, @icono);";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", categoria.Nombre),
                new SQLiteParameter("@descripcion", categoria.Descripcion),
                new SQLiteParameter("@icono", categoria.Icono));
        }
        public static void Actualizar(Categoria categoria)
        {
            string sql = "UPDATE Categoria SET Nombre = @nombre, Descripcion = @descripcion, Icono = @icono WHERE Id = @id;";

            Db.Ejecutar(sql,
                new SQLiteParameter("@nombre", categoria.Nombre),
                new SQLiteParameter("@descripcion", categoria.Descripcion),
                new SQLiteParameter("@icono", categoria.Icono),
                new SQLiteParameter("@id", categoria.Id));
        }

        public static void Eliminar(int id)
        {
            string sql = "DELETE FROM Categoria WHERE Id = @id;";
            Db.Ejecutar(sql,
                new SQLiteParameter("@id", id));
        }

        public static List<Categoria> ObtenerTodos()
        {
            DataTable tabla = Db.Consultar(
                "SELECT * FROM Categoria ORDER BY Nombre;");
            List<Categoria> lista = new List<Categoria>();
            foreach (DataRow fila in tabla.Rows)
            {
                lista.Add(DesdeFila(fila));
            }
            return lista;
        }

        public static Categoria DesdeFila(DataRow fila)
        {
            Categoria categoria = new Categoria();
            categoria.Id = Convert.ToInt32(fila["Id"]);
            categoria.Nombre = fila["Nombre"].ToString();
            categoria.Descripcion = fila["Descripcion"].ToString();
            categoria.Icono = fila["Icono"].ToString();
            return categoria;
        }

    }
}
