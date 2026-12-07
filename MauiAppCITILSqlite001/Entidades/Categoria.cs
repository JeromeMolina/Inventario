namespace MauiAppCITILSqlite001.Entidades
{
    /// <summary>Tabla MAESTRO del maestro-detalle.</summary>
    public class Categoria
    {
        public int Id { get; set; }                       // PK
        public string Nombre { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string Icono { get; set; } = "📦";         // NUEVO: emoji que identifica la categoría

        // ---- Datos calculados (no son columnas de la tabla) ----
        public int NumProductos { get; set; }
        public double ValorInventario { get; set; }

        public string Resumen => NumProductos == 1 ? "1 producto" : $"{NumProductos} productos";
        public string NombreConIcono => $"{Icono} {Nombre}";
    }
}
