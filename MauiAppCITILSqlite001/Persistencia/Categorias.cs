using Dapper;
using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Categorias
    {
        private readonly BaseDatos _bd;

        public Categorias(BaseDatos bd) => _bd = bd;

        public Categoria Crear(string nombre, string descripcion, string icono)
        {
            var nuevoId = _bd.Conexion.ExecuteScalar<int>(
                "INSERT INTO Categorias (Nombre, Descripcion, Icono) VALUES (@Nombre, @Descripcion, @Icono);" +
                "SELECT last_insert_rowid();",
                new { Nombre = nombre, Descripcion = descripcion, Icono = icono });

            return new Categoria { Id = nuevoId, Nombre = nombre, Descripcion = descripcion, Icono = icono };
        }

        /// <summary>Lista las categorías incluyendo cuántos productos tiene cada una y el valor de su inventario.</summary>
        public List<Categoria> Leer()
        {
            return _bd.Conexion.Query<Categoria>(@"
                SELECT c.Id, c.Nombre, c.Descripcion, COALESCE(c.Icono, '📦') AS Icono,
                       COUNT(p.Id) AS NumProductos,
                       COALESCE(SUM(p.Precio * p.Stock), 0) AS ValorInventario
                FROM Categorias c
                LEFT JOIN Productos p ON p.CategoriaId = c.Id
                GROUP BY c.Id, c.Nombre, c.Descripcion, c.Icono
                ORDER BY c.Nombre").AsList();
        }

        public Categoria? LeerPorId(int id)
        {
            return _bd.Conexion.QueryFirstOrDefault<Categoria>(
                "SELECT * FROM Categorias WHERE Id = @Id", new { Id = id });
        }

        public bool Actualizar(int id, string nombre, string descripcion, string icono)
        {
            var afectados = _bd.Conexion.Execute(
                "UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion, Icono = @Icono WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Descripcion = descripcion, Icono = icono });
            return afectados > 0;
        }

        /// <summary>Elimina la categoría y, en la misma transacción, todos sus productos (detalle).</summary>
        public bool Eliminar(int id)
        {
            using var tx = _bd.Conexion.BeginTransaction();
            _bd.Conexion.Execute("DELETE FROM Productos WHERE CategoriaId = @Id", new { Id = id }, tx);
            var afectados = _bd.Conexion.Execute("DELETE FROM Categorias WHERE Id = @Id", new { Id = id }, tx);
            tx.Commit();
            return afectados > 0;
        }
    }
}
