namespace MauiAppCITILSqlite001.Entidades
{
    /// <summary>Tabla DETALLE del maestro-detalle (pertenece a una Categoria).</summary>
    public class Producto
    {
        public int Id { get; set; }                       // PK
        public string Nombre { get; set; } = "";
        public string Marca { get; set; } = "";           // NUEVO: marca del producto
        public string Descripcion { get; set; } = "";
        public double Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }              // FK -> Categorias.Id

        // ---- Propiedades calculadas para la interfaz ----
        public string PrecioTexto => $"$ {Precio:N2}";
        public string StockTexto => Stock == 1 ? "1 unidad" : $"{Stock} unidades";
        public bool StockBajo => Stock <= 5;
        public string MarcaTexto => string.IsNullOrWhiteSpace(Marca) ? "Sin marca" : Marca;
    }
}
