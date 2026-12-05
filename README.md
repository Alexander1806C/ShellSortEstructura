# Shell Sort en C# .NET 10

Proyecto académico de Estructura de Datos, Ingeniería en Informática, TecNM Campus Monclova.
Alumno: **Nombre del alumno** (completar antes de entregar).

## Inicio rápido

1. Extrae TODO el ZIP. Instala el SDK de .NET 10. Para editar visualmente utiliza Visual Studio 2026 con la carga de trabajo Desarrollo de escritorio de .NET.
2. Abre `ShellSortCompleto.sln`. Los tres proyectos deben aparecer. Establece `ShellSort.Forms` como proyecto de inicio.
3. Abre `Form1.cs` con **Ver diseñador**. Se incluyen `Form1.Designer.cs` y `Form1.resx`.
4. Ejecuta con F5. La interfaz requiere Windows. La consola y biblioteca funcionan también en Linux.

Con .NET CLI, desde esta carpeta:

```sh
dotnet build ShellSortCompleto.sln -c Release -m:1
dotnet run --project ShellSort.Forms -c Release
dotnet run --project ShellSort.Benchmark -c Release -- --test
dotnet run --project ShellSort.Benchmark -c Release -- --sizes 100,1000,10000,50000,100000 --types int,double,decimal,char,string --reps 3 --seed 2026 --out Resultados_locales --trace
```

En Windows también puedes usar `IniciarForms.cmd`, `EjecutarPruebas.cmd` y `EjecutarBenchmark.cmd`. El SDK debe estar en PATH. Los resultados incluidos proceden de una ejecución real en Linux, no de una captura simulada de Windows.

## Estructura

- `ShellSort.Core`: implementación propia, genérica, métricas, generador y lectura de entradas.
- `ShellSort.Forms`: interfaz Windows Forms completa, diseñador y recursos.
- `ShellSort.Benchmark`: consola, referencia Array.Sort y pruebas automáticas sin paquetes externos.
- `Ejemplos`: archivos de entrada de los cinco tipos.
- `Resultados`: 450 mediciones verificadas, resumen, entorno y 98 estados del ejemplo.
- `Documentacion`: análisis, guion de 18 minutos, reporte de resultados y matriz de requisitos.

## Uso del formulario

Selecciona tipo y sentido. Escribe un dato y pulsa **Agregar** o Enter. También puedes pegar varios datos en la entrada, cargar un TXT/CSV de una columna o generar datos con cantidad y escenario. Usa un dato por línea o punto y coma. Para decimales utiliza punto: `3.14; -2.5; 0`. La coma no es un separador admitido. Las palabras pueden contener espacios internos. Se descartan líneas vacías y espacios al principio/final.

Pulsa **Ordenar / medir**. Consulta las columnas original/ordenado y los contadores. La tabla limita la vista a 500 filas, pero ordena todos los datos y Exportar guarda todos. El máximo es 1 000 000 de datos y los archivos cargados deben pesar como máximo 20 MB.

Con **traza** activa y hasta 30 datos, Anterior/Siguiente recorren la ejecución. Verde señala posicionInsercion y rojo la posición señalada; las flechas doradas marcan ambas. El guion es el hueco lógico, mientras numeroGuardado conserva el valor. En más de 30 datos se mantienen las métricas y se omite la traza para no agotar memoria. El ejemplo inicial es el mismo de la presentación: `23;12;1;8;34;54;2;3;19;7`.

`char` significa una unidad UTF-16 (A, b, ñ). Algunos emojis requieren dos unidades y se rechazan. Las cadenas usan comparación ordinal: distingue mayúsculas y acentos, no es el orden de un diccionario español. Double rechaza NaN e infinitos al leer. Se admiten negativos y repetidos.

La consola imprime una tabla con la mediana en milisegundos y ticks, las comparaciones, las escrituras y el tiempo de referencia por condición. `Resultados/mediciones.csv` contiene cada repetición del benchmark original.

## Métricas y validez

Una comparación es una llamada al comparador entre datos. No se cuentan condiciones de índices, lectura ni validación. Un movimiento es una escritura en el arreglo, incluidos desplazamientos y reinserciones que dejan el valor donde estaba. Guardar en numeroGuardado se informa aparte. No se hacen intercambios de pares (swaps): cero. No sumar guardados a movimientos sin cambiar explícitamente la definición.

Stopwatch.GetTimestamp mide ticks del reloj de alta resolución. Milisegundos = ticks × 1000 / Stopwatch.Frequency. Estos ticks no son los de DateTime. Tiempo incluye algoritmo, contadores y comprobaciones de cancelación, pero excluye parseo, clones de entrada, referencia, validación, trazas y dibujo. La traza se genera en otra ejecución. El formulario hace un calentamiento previo sobre una copia.

El ordenamiento principal no usa Array.Sort, List.Sort ni OrderBy. Array.Sort aparece únicamente en la consola como referencia/validación y para calcular la mediana de tiempos.

## Entrega y límites de comprobación

La solución compiló en Release con .NET 10, sin errores ni advertencias. Pasaron 1765 verificaciones automáticas. El formulario se compiló para Windows desde Linux, pero su ejecución visual debe comprobarse en un equipo Windows antes de grabar. Consulta `Documentacion/PRUEBA_MANUAL_WINDOWS.md`.

Se proporciona el guion y la presentación. Quedan a cargo del alumno completar su nombre, ensayar, grabar el video real de 15 a 20 minutos a 1080p y publicarlo en YouTube. No se ha creado una publicación ni un repositorio remoto en tu cuenta.

Para crear tu repositorio desde esta carpeta: `git init`, `git add .`, `git commit -m "Proyecto Shell Sort .NET 10"`. Después agrega el remoto de tu cuenta y publica. No agregues bin, obj o .vs. El .gitignore ya los excluye.

## Presentación editable

Abre `ShellSort_Completo_Presentacion.pptx`. La exposición usa las primeras 22 diapositivas. Las siguientes 98 muestran todos los estados del ejemplo con flechas y contadores. El guion indica qué pasos mostrar durante el video.
