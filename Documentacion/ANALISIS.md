# Análisis de Shell Sort

## Qué es y qué hace

Donald Shell propuso un ordenamiento por inserción con distancias decrecientes. Reorganiza el mismo conjunto de datos según un comparador, sin cambiar su cantidad. Ordena grupos de posiciones que difieren en un salto. Al llegar a salto 1, el grupo abarca todo el arreglo y termina ordenado.

Esta implementación usa división entera: `salto = n / 2`, luego `salto /= 2` hasta 1. Para n=10: 5, 2, 1. No confundir estos resultados con la secuencia de Knuth 1,4,13,... ni otras secuencias.

## Funcionamiento y corrección

Para cada salto, posicionActual recorre desde salto hasta n−1. numeroGuardado conserva el valor que se insertará. Mientras haya un elemento anterior del mismo grupo y quede después del guardado en el orden solicitado, se desplaza ese elemento una posición de grupo hacia adelante. Finalmente se escribe el valor guardado en posicionInsercion.

Invariante: antes de insertar, el prefijo ya recorrido de cada grupo está ordenado con el criterio elegido. Desplazar los elementos que deben ir después y colocar el guardado mantiene el invariante. Al acabar una pasada, todos los grupos están ordenados para ese salto. Salto 1 tiene un único grupo: el arreglo completo. El guardado temporal evita perder elementos. Cada desplazamiento reduce posicionInsercion y el salto acaba en cero, por lo que termina.

## Propiedades

Es iterativo y no recursivo. El algoritmo base trabaja in-place y requiere O(1) espacio auxiliar, bajo un comparador sin memoria variable. La entrada ocupa O(n). La interfaz mantiene copia original y resultado (O(n)); guardar todos los estados usa O(n × cantidad de eventos), por eso la traza está limitada a 30 datos.

No es estable. Con claves etiquetadas `[2A, 2B, 1C, 3D]`, salto 2 produce `[1C, 2B, 2A, 3D]`. La pasada con salto 1 mantiene B antes de A aunque ambos tienen clave 2. No desplazar iguales dentro de un grupo no garantiza estabilidad entre grupos.

## Complejidad para saltos por mitades

Ω es una cota inferior, O una superior y Θ una cota ajustada. Estos símbolos no significan por sí solos mejor, peor y promedio. Se debe indicar a qué caso se aplica la cota.

**Mejor caso: Θ(n log n), por tanto Ω(n log n).** Con la entrada ya ordenada, cada inserción hace una comparación y una reinserción. Hay p=⌊log₂ n⌋ pasadas. El número exacto de comparaciones es C = Σ(n−salto) = pn − Σ salto. La suma de saltos es menor que n y p crece como log n. No existe salida anticipada. Para n=10: (10−5)+(10−2)+(10−1)=22. Para n=100000: 1500006.

**Peor caso: Θ(n²), por tanto O(n²).** En una pasada con salto h hay h grupos de aproximadamente n/h elementos. Inserción puede requerir O((n/h)²) por grupo; la pasada cuesta O(n²/h). Sumando saltos por mitades se obtiene O(n²). Hay familias adversarias que dejan muchas inversiones para la pasada final, por lo que la cota es ajustada. Un arreglo invertido no representa necesariamente ese peor caso.

**Promedio: no se atribuye aquí una Θ exacta a la secuencia original.** Para datos numéricos distintos y permutaciones uniformes, una cota inferior general de Shellsort de p pasadas es Ω(p n^(1+1/p)); con p del orden de log n da Ω(n log n). La cota superior O(n²) sigue siendo válida. No se puede reemplazar este intervalo por Θ(n^1.5) sin una justificación específica de secuencia y distribución. La literatura distingue los incrementos y el modelo aleatorio. El benchmark reporta rendimiento empírico, no una demostración de la Θ del promedio. Esta precisión debe explicarse al profesor aunque la rúbrica pida “caso promedio (Θ)”.

**Espacio auxiliar del núcleo: O(1).** Si se incluye la traza, las copias ya no son constantes.

Se supone que cada comparación cuesta O(1) para int, double, decimal y char. Comparar strings puede recorrer hasta L caracteres, así que una cota de peor tiempo es O(n² L), más las operaciones auxiliares. Los movimientos copian referencias a strings, no su texto completo.

## Cuándo usarlo

Sirve para estudiar inserción con saltos, conjuntos moderados en memoria y situaciones que admiten inestabilidad y poca memoria auxiliar. En datos casi ordenados puede funcionar bien, pero esta versión aún hace log n pasadas; inserción simple puede aprovechar mejor ciertos casos pequeños o casi ordenados. Los saltos grandes mueven valores lejanos antes de la pasada final.

Evitarlo cuando se necesita estabilidad, garantía O(n log n) de peor caso, datos externos a memoria o conjuntos enormes con tiempos estrictos. En esos casos se debe evaluar un algoritmo que cumpla esas propiedades. No afirmar que siempre supera a QuickSort ni que el orden invertido es su peor entrada.

## Genericidad y sentido

`Ordenar<T>` recibe `T[]` y un `Comparison<T>` opcional. Sin delegado, usa `Comparer<T>.Default`, que aprovecha IComparable<T> en los tipos admitidos. El comparador devuelve negativo, cero o positivo. En ascendente se desplaza cuando resultado>0; en descendente, cuando resultado<0. No se niega el resultado, evitando el desbordamiento de -int.MinValue.

Se conservan nombres descriptivos: numeros (arreglo de T, aunque pueda contener palabras), salto, posicionActual, posicionInsercion, posicionComparada, numeroGuardado, comparaciones, movimientos y guardados.

## Referencias

- Jiang, Li y Vitányi. *A Lower Bound on the Average-Case Complexity of Shellsort*. Journal of the ACM, 2000. https://homepages.cwi.nl/~paulv/papers/shellsort.pdf
- Indian Institute of Science. *Shell Sort*, notas de estructuras y algoritmos. https://gtl.csa.iisc.ac.in/dsa/node197.html
- Microsoft. *Upgrade a Windows Forms app to .NET 10*. https://learn.microsoft.com/en-us/dotnet/desktop/winforms/migration/how-to-upgrade-winforms
- Microsoft. *Stopwatch Class*. https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.stopwatch
- Evidencia experimental: Resultados/entorno.json, mediciones.csv y resumen.json de este proyecto.
