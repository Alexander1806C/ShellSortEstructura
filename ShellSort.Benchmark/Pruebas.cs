using ShellSort.Core;
namespace ShellSort.Benchmark;
internal static class Pruebas
{
    private static int verificaciones;
    private static void Verificar(bool condicion,string mensaje)
    {
        verificaciones++;
        if(!condicion) throw new Exception("PRUEBA FALLIDA: "+mensaje);
    }
    public static void Ejecutar()
    {
        Probar<int>(); Probar<double>(); Probar<decimal>(); Probar<char>(); Probar<string>();
        int[] numeros=[3,1,2];
        Metricas metricas=OrdenadorShell.Ordenar(numeros);
        Verificar(metricas.Comparaciones==3 && metricas.Movimientos==4 && metricas.GuardadosTemporales==2,"contadores manuales [3,1,2]");
        int[] ordenados=[1,2,3]; metricas=OrdenadorShell.Ordenar(ordenados);
        Verificar(metricas.Comparaciones==2 && metricas.Movimientos==2,"reinserción sin desplazamiento");
        int[] extremos=[int.MinValue,0,int.MaxValue,-1];
        OrdenadorShell.Ordenar(extremos,true,(a,b)=>a<b?int.MinValue:a>b?int.MaxValue:0);
        Verificar(extremos.SequenceEqual(new[]{int.MaxValue,0,-1,int.MinValue}),"comparador extremo descendente");
        var registro=new[]{(Clave:2,Id:"A"),(Clave:2,Id:"B"),(Clave:1,Id:"C"),(Clave:3,Id:"D")};
        OrdenadorShell.Ordenar(registro,comparar:(a,b)=>a.Clave.CompareTo(b.Clave));
        Verificar(registro[1].Id=="B" && registro[2].Id=="A","contraejemplo de estabilidad");
        var pasos=new List<Paso<int>>();
        int[] ejemplo=[23,12,1,8,34,54,2,3,19,7];
        var sinTraza=OrdenadorShell.Ordenar((int[])ejemplo.Clone());
        var conTraza=OrdenadorShell.Ordenar(ejemplo,observar:pasos.Add);
        Verificar(conTraza.Comparaciones==sinTraza.Comparaciones && conTraza.Movimientos==sinTraza.Movimientos,"traza no altera contadores");
        Verificar(pasos[0].Valores.SequenceEqual(new[]{23,12,1,8,34,54,2,3,19,7}),"copias independientes del historial");
        Verificar(ejemplo.SequenceEqual(new[]{1,2,3,7,8,12,19,23,34,54}),"ejemplo de diez");
        using var cancelar=new CancellationTokenSource(); cancelar.Cancel();
        bool cancelado=false;
        try { OrdenadorShell.Ordenar(new[]{3,2,1},cancelacion:cancelar.Token); }
        catch(OperationCanceledException){cancelado=true;}
        Verificar(cancelado,"cancelación");
        Verificar(Datos.Leer<double>("1.5; -2.3\n0").Length==3,"entrada double");
        bool invalido=false;try{Datos.Leer<double>("NaN");}catch(FormatException){invalido=true;}
        Verificar(invalido,"rechazo de NaN en interfaz");
        Console.WriteLine($"PRUEBAS OK: {verificaciones} verificaciones. Tipos, sentidos, vacíos, repetidos, límites, traza y contadores.");
    }
    private static void Probar<T>()
    {
        Comparison<T> comparar=Datos.Comparacion<T>();
        for(int semilla=0;semilla<25;semilla++)
        foreach(int cantidad in new[]{0,1,2,3,10,31,100})
        foreach(bool descendente in new[]{false,true})
        {
            T[] actual=Datos.Generar<T>(cantidad,semilla,"Aleatorio",descendente);
            T[] esperado=(T[])actual.Clone();
            Array.Sort(esperado,Comparer<T>.Create(descendente?(a,b)=>comparar(b,a):comparar));
            OrdenadorShell.Ordenar(actual,descendente,comparar);
            Verificar(actual.SequenceEqual(esperado),$"{typeof(T).Name} {cantidad} {semilla} {descendente}");
        }
        T[] repetidos=new T[12];Array.Fill(repetidos,Datos.Generar<T>(1,1,"Aleatorio",false)[0]);
        var metricas=OrdenadorShell.Ordenar(repetidos,comparar:comparar);
        Verificar(metricas.Movimientos==metricas.GuardadosTemporales,"iguales sin desplazamientos");
    }
}
