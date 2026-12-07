using System.Globalization;

namespace MauiAppCITILSqlite001.Utilidades
{
    /// <summary>Lectura segura de números escritos por el usuario (acepta "2.5" y "2,5").</summary>
    public static class Lectura
    {
        public static bool TryPrecio(string? texto, out double valor)
        {
            valor = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;
            var t = texto.Trim().Replace(',', '.');
            return double.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out valor) && valor >= 0;
        }

        public static bool TryStock(string? texto, out int valor)
        {
            valor = 0;
            return int.TryParse(texto?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out valor) && valor >= 0;
        }

        public static string PrecioATexto(double precio) => precio.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
