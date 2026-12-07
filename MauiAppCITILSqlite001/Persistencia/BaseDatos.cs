using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppCITILSqlite001.Persistencia
{
    /// <summary>
    /// Administra UNA sola conexión SQLite para toda la app, crea las tablas
    /// (en el orden correcto) y actualiza bases de datos creadas con versiones anteriores.
    /// </summary>
    public class BaseDatos
    {
        public const string NombreBdd = "inventario.db";
        public SqliteConnection Conexion { get; }

        public BaseDatos()
        {
            string ruta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                NombreBdd);

            Conexion = new SqliteConnection($"Data Source={ruta}");
            Conexion.Open();
            Conexion.Execute("PRAGMA foreign_keys = ON;");

            CrearTablas();
            Migrar();
            CargarDatosDeEjemploSiCorresponde();
        }

        private void CrearTablas()
        {
            // 1) Primero el maestro...
            Conexion.Execute(@"
                CREATE TABLE IF NOT EXISTS Categorias (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre      TEXT NOT NULL,
                    Descripcion TEXT,
                    Icono       TEXT DEFAULT '📦'
                )");

            // 2) ...luego el detalle, con su clave foránea
            Conexion.Execute(@"
                CREATE TABLE IF NOT EXISTS Productos (
                    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Nombre      TEXT NOT NULL,
                    Marca       TEXT DEFAULT '',
                    Descripcion TEXT,
                    Precio      REAL NOT NULL,
                    Stock       INTEGER NOT NULL,
                    CategoriaId INTEGER NOT NULL,
                    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) ON DELETE CASCADE
                )");
        }

        /// <summary>Si la BD vieja (de clase) no tiene las columnas nuevas, las agrega sin perder datos.</summary>
        private void Migrar()
        {
            AsegurarColumna("Categorias", "Icono", "TEXT DEFAULT '📦'");
            AsegurarColumna("Productos", "Marca", "TEXT DEFAULT ''");
        }

        private void AsegurarColumna(string tabla, string columna, string definicion)
        {
            var columnas = Conexion.Query<string>($"SELECT name FROM pragma_table_info('{tabla}')").AsList();
            if (!columnas.Contains(columna, StringComparer.OrdinalIgnoreCase))
                Conexion.Execute($"ALTER TABLE {tabla} ADD COLUMN {columna} {definicion}");
        }

        /// <summary>Solo la primera vez que se abre la app y con la BD vacía.</summary>
        private void CargarDatosDeEjemploSiCorresponde()
        {
            const string clave = "datos_ejemplo_cargados";
            if (Preferences.Default.Get(clave, false)) return;

            int existentes = Conexion.ExecuteScalar<int>("SELECT COUNT(*) FROM Categorias");
            if (existentes == 0)
            {
                using var tx = Conexion.BeginTransaction();

                int Cat(string n, string d, string i) => Conexion.ExecuteScalar<int>(
                    "INSERT INTO Categorias (Nombre, Descripcion, Icono) VALUES (@n, @d, @i); SELECT last_insert_rowid();",
                    new { n, d, i }, tx);

                void Prod(string n, string m, string d, double p, int s, int c) => Conexion.Execute(
                    "INSERT INTO Productos (Nombre, Marca, Descripcion, Precio, Stock, CategoriaId) VALUES (@n, @m, @d, @p, @s, @c)",
                    new { n, m, d, p, s, c }, tx);

                int comestibles = Cat("Comestibles", "Alimentos no perecibles", "🍎");
                int perecibles = Cat("Perecibles", "Productos de corta duración", "🥛");
                int aseo = Cat("Aseo", "Limpieza e higiene personal", "🧼");
                int tecno = Cat("Tecnología", "Accesorios y electrónica", "💻");

                Prod("Atún en lata", "Real", "Atún en aceite, 170 g", 1.85, 40, comestibles);
                Prod("Aceite de oliva", "Olivetto", "Botella de 500 ml", 6.50, 12, comestibles);
                Prod("Arroz", "Gustadina", "Funda de 2 kg", 2.40, 3, comestibles);
                Prod("Leche entera", "Vita", "Caja de 1 litro", 1.15, 60, perecibles);
                Prod("Yogurt natural", "Toni", "Vaso de 200 g", 0.95, 4, perecibles);
                Prod("Pasta dental", "Colgate", "Tubo de 100 ml", 2.10, 25, aseo);
                Prod("Jabón líquido", "Dove", "Frasco de 400 ml", 3.75, 18, aseo);
                Prod("Mouse inalámbrico", "Logitech", "Conexión USB, 1200 DPI", 14.90, 8, tecno);

                tx.Commit();
            }
            Preferences.Default.Set(clave, true);
        }
    }
}
