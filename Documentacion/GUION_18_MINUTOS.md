# Guion de exposición: 18 minutos

Alumno: **Nombre del alumno**. Carrera: Ingeniería en Informática. Materia: Estructura de Datos. Institución: TecNM Campus Monclova.

Este es un guion de voz con acciones y pausas de demostración, no una grabación. Ensaya con cronómetro y ajusta tu velocidad para quedar entre 15 y 20 minutos. Meta: 18:00. No leas los 98 estados del anexo completos: selecciona los indicados y conserva los demás para preguntas. El número de diapositiva visible corresponde al orden final.

## 0:00–1:30 | Portada e introducción (diapositivas 1–2)

**Voz:** Hola, soy [nombre completo], estudiante de Ingeniería en Informática del TecNM Campus Monclova. Para la materia Estructura de Datos voy a presentar Shell Sort. El objetivo es explicar su funcionamiento, implementarlo desde cero en C# con .NET 10 y contrastar lo que predice la teoría con mediciones reales.

La solución contiene una biblioteca compartida, una aplicación Windows Forms y una consola para pruebas de rendimiento. La biblioteca permite ordenar enteros, decimales, caracteres y palabras en ambos sentidos. Primero veremos el principio de los saltos y un ejemplo de diez números. Después explicaré sus propiedades y complejidad, recorreré el código y demostraré la interfaz y el benchmark.

Una distinción que mantendré durante la exposición es que el tiempo de dibujar los pasos no debe confundirse con el tiempo de ordenar. Por eso el programa mide sin animación y construye el historial en otra ejecución.

**Acción:** Señala la agenda. Mantén una pausa breve entre secciones y abre la solución para tenerla preparada sin cambiar todavía de pantalla.

## 1:30–6:00 | Fundamento y ejemplo (diapositivas 3–8 y anexo)

**1:30–2:25, voz:** Shell Sort es una variante del ordenamiento por inserción. Inserción simple compara vecinos y desplaza elementos hasta poder colocar el valor que tiene guardado. Shell Sort comienza comparando posiciones más lejanas. El salto indica la distancia entre los miembros de un grupo. Ordena esos grupos, reduce la distancia y repite. En nuestra versión, calculamos n dividido entre dos y luego dividimos cada salto entre dos mediante división entera. Con diez datos usamos cinco, dos y uno.

La pasada con salto cinco forma cinco grupos: posiciones cero y cinco, uno y seis, dos y siete, tres y ocho, cuatro y nueve. Las posiciones del arreglo empiezan en cero. Al terminar una pasada cada grupo está ordenado, pero el arreglo completo puede seguir desordenado. La pasada con salto uno abarca todo el arreglo y completa el ordenamiento.

**2:25–3:10, acción y voz:** Muestra el diagrama de flujo. Para cada posición guardamos el valor en numeroGuardado. posicionInsercion marca el hueco lógico. Si existe un elemento anterior del grupo, lo comparamos. Si debe quedar después del guardado, lo desplazamos y retrocedemos un salto. Si ya podemos insertar o llegamos al principio, escribimos el guardado. Al acabar todas las posiciones reducimos el salto.

**3:10–4:40, acción:** Muestra el ejemplo original de diez valores. Ve al anexo y busca la comparación de 12 con 2 durante salto 5. Avanza sólo esos estados: guardar 2, comparar 12 contra 2, desplazar 12 a posición 6 e insertar 2 en posición 1. Explica cada flecha despacio. Vuelve a la diapositiva de resumen de pasadas.

**Voz:** La flecha señala el elemento que estamos comparando y el lugar donde vamos a insertar. El guion no significa que eliminamos un número: el valor permanece seguro en numeroGuardado. Como doce es mayor que dos, doce pasa de la posición uno a la seis y dos ocupa la uno. Con salto cinco, el arreglo termina como vemos en la segunda fila. Con salto dos, varios números ya se acercan a su lugar final, pero todavía aparecen ocho después de doce y veintitrés después de treinta y cuatro. Salto uno resuelve las inversiones restantes.

El resultado es uno, dos, tres, siete, ocho, doce, diecinueve, veintitrés, treinta y cuatro y cincuenta y cuatro. La misma ejecución genera treinta y una comparaciones y treinta y cuatro escrituras. Esos números dependen de qué contamos, definición que explicaré al revisar el código.

**4:40–6:00, voz y acción:** Muestra propiedades. El algoritmo es iterativo: usa ciclos y no llamadas recursivas. Trabaja sobre el mismo arreglo y necesita una cantidad constante de memoria auxiliar. La interfaz sí guarda otras copias para comparar original y resultado.

Shell Sort no es estable. Para demostrarlo, sigo las claves dos A y dos B. Inicialmente A aparece antes que B. En salto dos, el uno C desplaza al dos A, dejando B antes que A. La última pasada no vuelve a cambiar esa relación. Aunque no desplacemos valores iguales dentro de un grupo, los saltos pueden modificar su orden relativo entre grupos.

**Acción:** Señala A y B antes y después. Mantén unos segundos la comparación visual.

## 6:00–8:00 | Casos de uso (diapositiva 9)

**Voz:** Shell Sort resulta útil para conjuntos moderados que caben en memoria y cuando interesa una implementación compacta con poco espacio auxiliar. También es útil para estudiar cómo una estrategia de saltos puede mejorar el comportamiento de inserción frente a elementos que están muy lejos de su lugar.

La elección depende de las propiedades que exige la aplicación. Si necesito conservar el orden original de registros que tienen la misma clave, esta implementación no cumple la estabilidad. Si requiero garantizar un peor caso de n log n, tampoco puedo prometerlo usando estos saltos. Para datos externos en disco o volúmenes muy grandes debo evaluar otras soluciones adecuadas a ese acceso y a ese tamaño.

En entradas casi ordenadas, Shell Sort puede tener buen comportamiento práctico, pero nuestra versión mantiene todas las pasadas. No tiene una salida anticipada. Por eso no puedo asegurar que sea mejor que inserción simple en todos los arreglos pequeños o casi ordenados. También importa la secuencia de saltos: no todas las variantes de Shell Sort tienen las mismas cotas.

**Acción de 35–45 segundos:** En Windows Forms, selecciona el escenario Casi ordenado y genera diez enteros. Señala que hay pocos valores fuera de lugar y vuelve a la presentación. No uses esa ejecución como prueba general de rendimiento. Da un ejemplo de registros con la misma calificación donde mantener su orden anterior sí sería importante.

## 8:00–10:30 | Complejidad (diapositivas 10–11)

**Voz:** Primero aclaro la notación. O expresa una cota superior, Omega una inferior y Theta una cota ajustada. No equivalen por sí solos a peor, mejor y promedio. Debemos indicar qué caso estamos analizando.

En el mejor caso el arreglo ya está ordenado. Cada inserción realiza una comparación y una escritura final. El número de operaciones de una pasada es n menos salto. Tenemos aproximadamente logaritmo base dos de n pasadas. Al sumar, obtenemos n por el número de pasadas menos la suma de los saltos. Eso da Theta de n log n. No se vuelve lineal porque seguimos revisando todos los saltos.

En el peor caso, con salto h tenemos aproximadamente h grupos de n entre h elementos. Inserción puede costar el cuadrado del tamaño de un grupo. Multiplicando por los grupos obtenemos O de n al cuadrado entre h. Al sumar los saltos por mitades llegamos a O de n al cuadrado. Existen entradas adversarias que alcanzan ese orden de crecimiento.

Para el promedio debo ser preciso. No estoy utilizando la secuencia de Knuth ni demostrando una Theta de n a la uno punto cinco. En la secuencia original el análisis promedio depende del modelo de datos. La literatura ofrece cotas, y aquí no asigno una Theta exacta sin justificarla. Para permutaciones uniformes se puede citar una cota inferior de n log n y mantener la superior cuadrática. Los tiempos experimentales que veremos no sustituyen esa demostración.

El espacio auxiliar del núcleo es O de uno. La traza usa memoria adicional proporcional a los estados guardados y al tamaño de cada copia. Para palabras, cada comparación puede examinar varios caracteres, así que su longitud también influye en el tiempo.

**Acción:** Calcula en pantalla el mejor caso con diez elementos: cinco más ocho más nueve igual a veintidós comparaciones. Señala que ese es un arreglo ya ordenado, diferente al ejemplo inicial desordenado de treinta y una.

## 10:30–14:00 | Código (diapositivas 12–17 y Visual Studio)

**10:30–11:15, acción y voz:** Abre la solución. ShellSort.Core contiene el algoritmo. Forms y Benchmark tienen una referencia a esa biblioteca. Así ambos ejecutan la misma lógica. Muestro Form1.cs, su archivo Designer y su archivo de recursos para comprobar que la interfaz está incluida en el proyecto.

**11:15–12:15, voz:** En OrdenadorShell.cs vemos Ordenar de T. T representa el tipo de los elementos. El comparador por defecto aprovecha IComparable de los tipos admitidos. También puedo pasar un delegado Comparison para definir el criterio. En palabras utilizamos comparación ordinal, por lo que mayúsculas, minúsculas y acentos se comparan por su representación, no como un diccionario español.

La variable salto controla la distancia. posicionActual recorre los datos. numeroGuardado conserva el elemento y posicionInsercion retrocede mientras se desplazan otros. Las variables tienen nombres que describen su función. Para ascendente desplazo cuando el resultado del comparador es positivo. Para descendente lo hago cuando es negativo. No niego el resultado, evitando problemas con el mínimo entero.

**12:15–13:15, voz y acción:** Señala los incrementos de contadores. Comparaciones aumenta una vez por llamada entre datos. Los límites del while no cuentan como comparación de datos. Movimientos cuenta escrituras en el arreglo. Incluye volver a escribir un valor en la misma posición. Los guardados temporales se cuentan aparte. No se realizan intercambios de dos elementos, por eso swaps es cero.

Stopwatch toma una marca al inicio y otra al final. Dividir los ticks por su frecuencia permite obtener milisegundos. La preparación de datos, las copias, la validación y la referencia quedan fuera. La instrumentación sí tiene un costo, de modo que el tiempo representa esta implementación con contadores.

**13:15–14:00, voz y acción:** Muestra el observador y Procesar de Form1. Cuando no se solicita traza no se crean copias por paso ni explicaciones. La interfaz primero mide sin traza y después obtiene los estados, solamente si hay treinta datos o menos. Para entradas grandes muestra hasta quinientas filas y exporta el resultado completo. Muestra dónde se limita la traza.

## 14:00–18:00 | Demostración y benchmark (diapositivas 18–21)

**14:00–15:30, acciones en vivo:**

- Carga int.txt, ascendente, Ordenar / medir. Señala 31 comparaciones y 34 escrituras. Cambia a descendente y vuelve a ordenar.
- Carga double.txt con tipo double. Muestra ambos sentidos. Si hay tiempo, repite con decimal para mostrar el quinto tipo adicional.
- Carga char.txt con tipo char y muestra ambos sentidos.
- Carga string.txt con tipo string y muestra ambos sentidos. No olvides cambiar el selector de tipo antes de cada archivo.

**Voz entre acciones:** Estos resultados permiten comprobar que los mismos ciclos ordenan diferentes tipos. La diferencia está en la lectura del dato y en el comparador. Cada vez que cambio la entrada o el sentido se invalida el resultado anterior. El tiempo mostrado excluye el dibujo.

**15:30–16:25, acciones en consola:** Ejecuta primero las pruebas, que reportan 1765 verificaciones. Ejecuta el benchmark completo con el comando del README. Mantén los resultados de la ejecución anterior abiertos mientras termina, identificándolos como una ejecución anterior del entorno documentado. Si tu equipo tarda más, inicia el benchmark antes de grabar y durante el video muestra el comando y la salida real ya terminada. No aceleres ocultando que cambiaste de ejecución.

**Voz:** Probamos cinco tamaños, cinco tipos, ambos sentidos y tres escenarios con tres repeticiones. Son cuatrocientas cincuenta mediciones. Cada ejecución utiliza una copia nueva. Array.Sort se usa sólo como referencia y validación. Conservo los tiempos en milisegundos y ticks, y los contadores exactos en CSV.

**16:25–17:30, voz y acción:** Muestra la tabla de resultados suministrada e identifica Debian, .NET 10.0.15 y la fecha. Para cien mil enteros ascendentes, las medianas fueron aproximadamente veintidós punto cinco milisegundos en aleatorios, cinco punto cero en ordenados y siete punto seis en invertidos. En esta ejecución, el invertido no fue el más costoso.

Los ordenados produjeron un millón quinientas mil seis comparaciones, como predice la suma de n menos salto. Los aleatorios hicieron más de cuatro millones. Los tiempos pequeños pueden tener ruido por JIT, planificación y carga del equipo. Por eso muestro mediana, mínimo y máximo, y no oculto resultados atípicos. La referencia tampoco tiene los mismos contadores que mi código, así que su tiempo no es una comparación de dos implementaciones con idéntico costo de instrumentación.

**17:30–18:00, cierre:** Shell Sort ordena por grupos con saltos decrecientes y termina con inserción de distancia uno. Es iterativo, usa memoria auxiliar constante en el núcleo y no es estable. La implementación genérica permite observar el mismo algoritmo en la interfaz y medirlo en consola. Las pruebas verifican el resultado y los contadores ayudan a relacionar la ejecución con la teoría. Los tiempos deben interpretarse dentro del equipo y del método utilizado. Gracias.

## Preparación de la grabación y YouTube

Graba pantalla a 1920×1080 o superior, con texto suficientemente grande y el micrófono probado. Usa al menos 30 fps para que los cambios se vean fluidos. Haz una prueba de audio de 20 segundos. Cierra notificaciones y evita música que dificulte entender la explicación. Abre de antemano solución, presentación, ejemplos y consola. Ensaya una vez con cronómetro; la duración final debe quedar entre 15 y 20 minutos.

Completa el nombre en la portada. Comprueba la interfaz en Windows con la lista PRUEBA_MANUAL_WINDOWS.md. Si vuelves a medir en tu equipo, conserva el nuevo entorno y aclara qué resultados expones. Verifica audio, duración y resolución del archivo final. Sube el video a tu cuenta de YouTube con la visibilidad que indique el docente y entrega el enlace. La publicación y grabación aún no se han realizado.

Título sugerido: “Shell Sort en C# .NET 10 | Ejemplo paso a paso y benchmark”.
Descripción: “Proyecto de Estructura de Datos, Ingeniería en Informática, TecNM Campus Monclova. Alumno: [nombre]. Implementación genérica de Shell Sort, Windows Forms, análisis de complejidad y pruebas de rendimiento. Repositorio: [enlace real]. Fuentes y metodología incluidas en el proyecto.”
