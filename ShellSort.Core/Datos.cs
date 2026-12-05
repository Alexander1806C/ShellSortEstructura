using System.Globalization;
namespace ShellSort.Core;

public static class Datos
{
    public static Comparison<T> Comparacion<T>() => typeof(T) == typeof(string)
        ? (a, b) => StringComparer.Ordinal.Compare((string?)(object?)a, (string?)(object?)b)
        : Comparer<T>.Default.Compare;

    public static T[] Generar<T>(int cantidad, int semilla, string escenario, bool descendente)
    {
        if (cantidad < 0 || cantidad > 1_000_000) throw new ArgumentOutOfRangeException(nameof(cantidad));
        var aleatorio = new Random(semilla);
        T[] valores = new T[cantidad];
        for (int posicion = 0; posicion < cantidad; posicion++)
        {
            object valor = typeof(T) == typeof(int) ? (object)aleatorio.Next(-1_000_000, 1_000_001)
                : typeof(T) == typeof(double) ? Math.Round(aleatorio.NextDouble() * 20000 - 10000, 3)
                : typeof(T) == typeof(decimal) ? (decimal)aleatorio.Next(-1_000_000, 1_000_001) / 100m
                : typeof(T) == typeof(char) ? (char)('A' + aleatorio.Next(26))
                : typeof(T) == typeof(string) ? Palabra(aleatorio)
                : throw new NotSupportedException("Tipo no admitido por el generador.");
            valores[posicion] = (T)valor;
        }
        if (escenario != "Aleatorio")
        {
            if (escenario is not ("Ordenado" or "Invertido" or "Casi ordenado"))
                throw new ArgumentException("Escenario desconocido.");
            // Preparación fuera de la medición principal. También usa nuestro algoritmo.
            OrdenadorShell.Ordenar(valores, descendente, Comparacion<T>());
            if (escenario == "Invertido") Array.Reverse(valores);
            if (escenario == "Casi ordenado" && cantidad > 1)
                for (int cambio = 0; cambio < Math.Max(1, cantidad / 100); cambio++)
                {
                    int posicion = aleatorio.Next(cantidad - 1);
                    (valores[posicion], valores[posicion + 1]) = (valores[posicion + 1], valores[posicion]);
                }
        }
        return valores;
    }
    private static string Palabra(Random aleatorio)
    {
        char[] letras = new char[aleatorio.Next(4, 13)];
        for (int posicion = 0; posicion < letras.Length; posicion++) letras[posicion] = (char)('a' + aleatorio.Next(26));
        return new string(letras);
    }
    public static T[] Leer<T>(string texto)
    {
        // Un valor por línea o separado por punto y coma. Decimal con punto.
        string[] entradas = texto.Replace("\r", "").Split(new[] { '\n', ';' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (entradas.Length == 0) throw new FormatException("Agrega al menos un dato.");
        if (entradas.Length > 1_000_000) throw new FormatException("Máximo un millón de datos.");
        T[] valores = new T[entradas.Length];
        for (int posicion = 0; posicion < entradas.Length; posicion++)
        {
            string entrada = entradas[posicion];
            object valor;
            if (typeof(T) == typeof(int)) valor = int.Parse(entrada, CultureInfo.InvariantCulture);
            else if (typeof(T) == typeof(double))
            {
                double numero = double.Parse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture);
                if (!double.IsFinite(numero)) throw new FormatException("Usa decimales finitos.");
                valor = numero;
            }
            else if (typeof(T) == typeof(decimal)) valor = decimal.Parse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture);
            else if (typeof(T) == typeof(char)) valor = entrada.Length == 1 ? entrada[0] : throw new FormatException("Cada carácter debe tener una sola unidad UTF-16.");
            else if (typeof(T) == typeof(string)) valor = entrada;
            else throw new NotSupportedException();
            valores[posicion] = (T)valor;
        }
        return valores;
    }
    public static string Texto<T>(T valor) => valor is IFormattable formato
        ? formato.ToString(null, CultureInfo.InvariantCulture) : valor?.ToString() ?? "";
}
