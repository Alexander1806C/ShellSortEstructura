using System.Diagnostics;
namespace ShellSort.Core;

public sealed record Metricas(long Comparaciones, long Movimientos, long GuardadosTemporales,
    long Ticks, double Milisegundos, bool IncluyeTraza)
{
    public long Intercambios => 0; // Esta implementación desplaza; no hace swaps.
}
public sealed record Paso<T>(T[] Valores, int Salto, int PosicionActual, int PosicionInsercion,
    T? NumeroGuardado, bool TieneGuardado, int PosicionSenalada, bool LugarDisponible,
    string Accion, string Explicacion, long Comparaciones, long Movimientos);

public static class OrdenadorShell
{
    // Ordena el arreglo recibido. Comparison<T> permite cualquier criterio explícito.
    // Comparer<T>.Default usa IComparable<T> cuando el tipo lo implementa.
    public static Metricas Ordenar<T>(T[] numeros, bool descendente = false,
        Comparison<T>? comparar = null, Action<Paso<T>>? observar = null,
        CancellationToken cancelacion = default)
    {
        ArgumentNullException.ThrowIfNull(numeros);
        comparar ??= Comparer<T>.Default.Compare;
        long comparaciones = 0, movimientos = 0, guardados = 0;
        void Registrar(string accion, string explicacion, int salto, int actual = -1,
            int insercion = -1, T? guardado = default, bool tieneGuardado = false,
            int senalada = -1, bool disponible = false)
        {
            // Ninguna copia del arreglo cuando no se solicita traza.
            if (observar is not null)
                observar(new Paso<T>((T[])numeros.Clone(), salto, actual, insercion,
                    guardado, tieneGuardado, senalada, disponible, accion, explicacion,
                    comparaciones, movimientos));
        }
        cancelacion.ThrowIfCancellationRequested();
        long inicio = Stopwatch.GetTimestamp();
        if (observar is not null) Registrar("Inicio", "Lista original. Las posiciones empiezan en cero.", numeros.Length / 2);
        for (int salto = numeros.Length / 2; salto > 0; salto /= 2)
        {
            if (observar is not null) Registrar("Pasada", $"Comparamos posiciones separadas por {salto}.", salto);
            for (int posicionActual = salto; posicionActual < numeros.Length; posicionActual++)
            {
                cancelacion.ThrowIfCancellationRequested();
                T numeroGuardado = numeros[posicionActual];
                guardados++;
                int posicionInsercion = posicionActual;
                if (observar is not null) Registrar("Guardar", "Conservamos el valor en numeroGuardado.", salto,
                    posicionActual, posicionInsercion, numeroGuardado, true, -1, true);
                while (posicionInsercion >= salto)
                {
                    int posicionComparada = posicionInsercion - salto;
                    comparaciones++; // Exactamente una invocación del comparador de datos.
                    int resultado = comparar(numeros[posicionComparada], numeroGuardado);
                    bool desplazar = descendente ? resultado < 0 : resultado > 0;
                    if (observar is not null) Registrar("Comparar", desplazar ? "Se requiere desplazar el valor señalado."
                        : "El valor ya puede insertarse aquí.", salto, posicionActual,
                        posicionInsercion, numeroGuardado, true, posicionComparada, true);
                    if (!desplazar) break;
                    numeros[posicionInsercion] = numeros[posicionComparada];
                    movimientos++; // Una escritura en el arreglo.
                    int destino = posicionInsercion;
                    posicionInsercion -= salto;
                    if (observar is not null) Registrar("Desplazar", $"Movemos de la posición {posicionInsercion} a {destino}.",
                        salto, posicionActual, posicionInsercion, numeroGuardado, true, destino, true);
                }
                if (posicionInsercion < salto)
                    if (observar is not null) Registrar("Límite", "Llegamos al inicio del grupo. No hay comparación de datos.",
                        salto, posicionActual, posicionInsercion, numeroGuardado, true, -1, true);
                numeros[posicionInsercion] = numeroGuardado;
                movimientos++; // Incluye reinserciones aunque el valor no cambie de posición.
                if (observar is not null) Registrar("Insertar", "Colocamos numeroGuardado en posicionInsercion.", salto,
                    posicionActual, posicionInsercion, numeroGuardado, true);
            }
            if (observar is not null) Registrar("Fin de pasada", $"El siguiente salto será {salto / 2} (división entera).", salto);
        }
        if (observar is not null) Registrar("Final", "Ordenamiento completado.", 0);
        long ticks = Stopwatch.GetTimestamp() - inicio;
        return new Metricas(comparaciones, movimientos, guardados, ticks,
            ticks * 1000.0 / Stopwatch.Frequency, observar is not null);
    }
}
