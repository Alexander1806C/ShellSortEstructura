using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using ShellSort.Core;

namespace ShellSort.Benchmark;
internal static class Program
{
    private static int Main(string[] argumentos)
    {
        try
        {
            if (argumentos.Contains("--test")) { Pruebas.Ejecutar(); return 0; }
            if (argumentos.Contains("--help"))
            {
                Console.WriteLine("--sizes 100,1000,10000,50000,100000 --reps 3 --types int,double,char,string --out Resultados --seed 2026 --trace\nEscenarios: aleatorio, ordenado e invertido relativos al sentido solicitado. Ambos sentidos. --test ejecuta pruebas.");
                return 0;
            }
            string Opcion(string nombre, string defecto)
            {
                int posicion = Array.IndexOf(argumentos, nombre);
                if (posicion < 0) return defecto;
                if (posicion + 1 == argumentos.Length) throw new ArgumentException("Falta valor para " + nombre);
                return argumentos[posicion + 1];
            }
            int[] tamanos = Opcion("--sizes", "100,1000,10000,50000,100000").Split(',').Select(int.Parse).ToArray();
            int repeticiones = int.Parse(Opcion("--reps", "3"));
            int semilla = int.Parse(Opcion("--seed", "2026"));
            if (repeticiones < 1 || repeticiones > 30 || tamanos.Any(n => n < 1 || n > 1_000_000)) throw new ArgumentException("Tamaños 1..1000000; repeticiones 1..30.");
            string[] tipos = Opcion("--types", "int,double,char,string").Split(',');
            string carpeta = Path.GetFullPath(Opcion("--out", "Resultados_locales"));
            Directory.CreateDirectory(carpeta);
            var filas = new List<Fila>();
            File.WriteAllText(Path.Combine(carpeta, "entorno.json"), JsonSerializer.Serialize(new {
                FechaUtc = DateTime.UtcNow, Sistema = RuntimeInformation.OSDescription,
                Arquitectura = RuntimeInformation.ProcessArchitecture.ToString(), Runtime = RuntimeInformation.FrameworkDescription,
                ProcesadoresLogicos = Environment.ProcessorCount, Stopwatch.Frequency, Stopwatch.IsHighResolution,
                Semilla = semilla, Repeticiones = repeticiones, Tamanos = tamanos, Tipos = tipos,
                Compilacion = "Ejecutar con -c Release; proceso actual no demuestra ausencia de ruido externo",
                Metodo = "2 calentamientos por tipo/sentido; clones y validación fuera del tiempo; Array.Sort solo referencia; orden de ejecución alternado; mismo dataset en cada repetición",
                Cpu = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? (File.Exists("/proc/cpuinfo") ? File.ReadLines("/proc/cpuinfo").FirstOrDefault(l => l.StartsWith("model name")) : "No reportada")
            }, new JsonSerializerOptions { WriteIndented = true }));
            using var csv = new StreamWriter(Path.Combine(carpeta, "mediciones.csv"), false, new UTF8Encoding(true));
            csv.WriteLine("tipo,n,escenario,sentido,repeticion,ms,ticks,comparaciones,movimientos,guardados,intercambios,referencia_ms,referencia_ticks,valido");
            foreach (string tipo in tipos)
            {
                switch (tipo.Trim())
                {
                    case "int": Medir<int>("int"); break;
                    case "double": Medir<double>("double"); break;
                    case "decimal": Medir<decimal>("decimal"); break;
                    case "char": Medir<char>("char"); break;
                    case "string": Medir<string>("string"); break;
                    default: throw new ArgumentException("Tipo desconocido: " + tipo);
                }
            }
            var resumen = filas.GroupBy(f => new { f.Tipo, f.N, f.Escenario, f.Sentido }).Select(g => new {
                g.Key.Tipo, g.Key.N, g.Key.Escenario, g.Key.Sentido,
                MedianaMs = Mediana(g.Select(f => f.Ms)), MinMs = g.Min(f => f.Ms), MaxMs = g.Max(f => f.Ms),
                MedianaTicks = Mediana(g.Select(f => (double)f.Ticks)),
                Comparaciones = g.First().Comparaciones, Movimientos = g.First().Movimientos,
                ReferenciaMedianaMs = Mediana(g.Select(f => f.ReferenciaMs)), Repeticiones = g.Count(), Valido = true
            }).ToArray();
            File.WriteAllText(Path.Combine(carpeta,"resumen.json"), JsonSerializer.Serialize(resumen,new JsonSerializerOptions{WriteIndented=true}));
            if (argumentos.Contains("--trace"))
            {
                int[] ejemplo = [23,12,1,8,34,54,2,3,19,7];
                var pasos = new List<Paso<int>>();
                OrdenadorShell.Ordenar(ejemplo, observar: pasos.Add);
                File.WriteAllText(Path.Combine(carpeta,"ejemplo_10_pasos.json"),JsonSerializer.Serialize(pasos,new JsonSerializerOptions{WriteIndented=true}));
            }
            Console.WriteLine("\nResumen por condición (mediana de las repeticiones)");
            Console.WriteLine("Tipo          n Escenario  Sentido        Shell ms         Ticks  Comparaciones  Escrituras   Ref. ms");
            foreach (var caso in resumen)
            {
                Console.WriteLine(FormattableString.Invariant(
                    $"{caso.Tipo,-7} {caso.N,7} {caso.Escenario,-10} {caso.Sentido,-11} {caso.MedianaMs,11:F6} {caso.MedianaTicks,13:0.#} {caso.Comparaciones,14} {caso.Movimientos,11} {caso.ReferenciaMedianaMs,10:F6}"));
            }
            Console.WriteLine($"Listo: {filas.Count} mediciones verificadas. Archivos en {carpeta}");
            return 0;

            void Medir<T>(string tipo)
            {
                Comparison<T> comparar = Datos.Comparacion<T>();
                foreach (bool descendente in new[] { false, true })
                {
                    // Invierte argumentos, no el signo: evita desbordar -int.MinValue.
                    Comparison<T> criterio = descendente ? (a,b) => comparar(b,a) : comparar;
                    var comparadorReferencia = Comparer<T>.Create(criterio);
                    for (int calentamiento = 0; calentamiento < 2; calentamiento++)
                    {
                        var datos = Datos.Generar<T>(1000,semilla + calentamiento,"Aleatorio",descendente);
                        OrdenadorShell.Ordenar((T[])datos.Clone(),descendente,comparar);
                        Array.Sort(datos,comparadorReferencia); // Solo calentamiento de referencia.
                    }
                    foreach (int cantidad in tamanos)
                    foreach (string escenario in new[]{"Aleatorio","Ordenado","Invertido"})
                    {
                        T[] original = Datos.Generar<T>(cantidad,semilla + cantidad,escenario,descendente);
                        for (int repeticion=1;repeticion<=repeticiones;repeticion++)
                        {
                            T[] copia = (T[])original.Clone(), referencia=(T[])original.Clone();
                            long ticksReferencia = 0;
                            void Referencia()
                            {
                                long inicio=Stopwatch.GetTimestamp();
                                Array.Sort(referencia,comparadorReferencia); // Permitido únicamente como referencia.
                                ticksReferencia=Stopwatch.GetTimestamp()-inicio;
                            }
                            if (repeticion % 2 == 0) Referencia();
                            Metricas metricas=OrdenadorShell.Ordenar(copia,descendente,comparar);
                            if (repeticion % 2 != 0) Referencia();
                            for(int posicion=0;posicion<cantidad;posicion++)
                                if(comparar(copia[posicion],referencia[posicion])!=0)
                                    throw new InvalidOperationException($"Validación falló: {tipo}, {cantidad}, {escenario}, posición {posicion}");
                            var fila=new Fila(tipo,cantidad,escenario,descendente?"Descendente":"Ascendente",repeticion,
                                metricas.Milisegundos,metricas.Ticks,metricas.Comparaciones,metricas.Movimientos,
                                ticksReferencia*1000.0/Stopwatch.Frequency);
                            filas.Add(fila);
                            csv.WriteLine(FormattableString.Invariant($"{tipo},{cantidad},{escenario},{fila.Sentido},{repeticion},{fila.Ms:R},{metricas.Ticks},{metricas.Comparaciones},{metricas.Movimientos},{metricas.GuardadosTemporales},0,{fila.ReferenciaMs:R},{ticksReferencia},true"));
                            csv.Flush();
                        }
                        Console.WriteLine($"{tipo,-7} n={cantidad,7} {escenario,-9} {(descendente?"DESC":"ASC")} OK");
                    }
                }
            }
        }
        catch (Exception error) { Console.Error.WriteLine(error.Message); return 1; }
    }
    private static double Mediana(IEnumerable<double> valores)
    {
        double[] copia=valores.ToArray();
        Array.Sort(copia); // Estadística del benchmark, no ordenamiento principal.
        int centro=copia.Length/2;
        return copia.Length%2==1?copia[centro]:(copia[centro-1]+copia[centro])/2;
    }
    private sealed record Fila(string Tipo,int N,string Escenario,string Sentido,int Repeticion,double Ms,long Ticks,long Comparaciones,long Movimientos,double ReferenciaMs);
}
