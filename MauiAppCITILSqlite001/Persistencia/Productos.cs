using Dapper;
using MauiAppCITILSqlite001.Entidades;

namespace MauiAppCITILSqlite001.Persistencia
{
    public class Productos
    {
        private readonly BaseDatos _bd;

        public Productos(BaseDatos bd) => _bd = bd;

        public Producto Crear(string nombre, string marca, string descripcion, double precio, int stock, int categoriaId)
        {
            int nuevoId = _bd.Conexion.ExecuteScalar<int>(
                "INSERT INTO Productos (Nombre, Marca, Descripcion, Precio, Stock, CategoriaId) " +
                "VALUES (@Nombre, @Marca, @Descripcion, @Precio, @Stock, @CategoriaId);" +
                "SELECT last_insert_rowid();",
                new { Nombre = nombre, Marca = marca, Descripcion = descripcion, Precio = precio, Stock = stock, CategoriaId = categoriaId });

            return new Producto
            {
                Id = nuevoId, Nombre = nombre, Marca = marca, Descripcion = descripcion,
                Precio = precio, Stock = stock, CategoriaId = categoriaId
            };
        }

        public List<Producto> Leer()
        {
            return _bd.Conexion.Query<Producto>("SELECT * FROM Productos ORDER BY Nombre").AsList();
        }

        public Producto? LeerPorId(int id)
        {
            return _bd.Conexion.QueryFirstOrDefault<Producto>(
                "SELECT * FROM Productos WHERE Id = @Id", new { Id = id });
        }

        public List<Producto> LeerPorCategoria(int categoriaId)
        {
            return _bd.Conexion.Query<Producto>(
                "SELECT * FROM Productos WHERE CategoriaId = @CategoriaId ORDER BY Nombre",
                new { CategoriaId = categoriaId }).AsList();
        }

        public bool Actualizar(int id, string nombre, string marca, string descripcion, double precio, int stock, int categoriaId)
        {
            var afectados = _bd.Conexion.Execute(
                "UPDATE Productos SET Nombre = @Nombre, Marca = @Marca, Descripcion = @Descripcion, " +
                "Precio = @Precio, Stock = @Stock, CategoriaId = @CategoriaId WHERE Id = @Id",
                new { Id = id, Nombre = nombre, Marca = marca, Descripcion = descripcion, Precio = precio, Stock = stock, CategoriaId = categoriaId });
            return afectados > 0;
        }

        public bool Eliminar(int id)
        {
            var afectados = _bd.Conexion.Execute("DELETE FROM Productos WHERE Id = @Id", new { Id = id });
            return afectados > 0;
        }
    }
}
