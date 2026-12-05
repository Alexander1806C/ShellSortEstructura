# Resultados medidos

Ejecución del 1 de diciembre de 2026, Release, SDK 10.0.404, runtime .NET 10.0.15, Debian 13 x64. CPU reportada: AMD EPYC 9V74, 9 procesadores lógicos disponibles. Ambiente compartido: las cifras no predicen exactamente otro equipo.

450 mediciones = 5 tipos × 5 tamaños × 3 escenarios × 2 sentidos × 3 repeticiones. Dos calentamientos por tipo/sentido. Semilla base 2026, semilla de datos 2026+n. Cada repetición recibe una copia nueva. Preparación y validación fuera del reloj. Referencia Array.Sort usa el mismo criterio y su tiempo se mide aparte. Los contadores instrumentan Shell Sort, pero no Array.Sort: la comparación temporal no mide algoritmos con igual instrumentación.

## Enteros, ascendente

| n | Escenario | Mediana ms | Mín–máx ms | Comparaciones | Escrituras | Array.Sort ms |
|---:|---|---:|---:|---:|---:|---:|
| 100 | Aleatorio | 0.020802 | 0.020010–0.022684 | 907 | 956 | 0.006089 |
| 100 | Ordenado | 0.163306 | 0.018908–7.531874 | 503 | 503 | 0.001512 |
| 100 | Invertido | 0.021963 | 0.020240–0.022273 | 668 | 763 | 0.002133 |
| 1000 | Aleatorio | 0.097476 | 0.079049–0.107201 | 15148 | 15681 | 0.053090 |
| 1000 | Ordenado | 0.042895 | 0.042764–0.043495 | 8006 | 8006 | 0.018207 |
| 1000 | Invertido | 0.050966 | 0.048984–0.051788 | 11716 | 12706 | 0.035053 |
| 10000 | Aleatorio | 1.529169 | 1.519424–1.574627 | 266918 | 271905 | 0.741745 |
| 10000 | Ordenado | 0.411609 | 0.386522–0.417929 | 120005 | 120005 | 0.333131 |
| 10000 | Invertido | 0.673863 | 0.527753–0.719501 | 172574 | 182561 | 0.549766 |
| 50000 | Aleatorio | 11.144095 | 10.483212–16.504665 | 1993321 | 2018505 | 4.430442 |
| 50000 | Ordenado | 2.297134 | 2.220779–2.398416 | 700006 | 700006 | 1.624182 |
| 50000 | Invertido | 3.346291 | 3.201935–3.415485 | 1046904 | 1096885 | 3.234924 |
| 100000 | Aleatorio | 22.540820 | 21.769881–23.283017 | 4265179 | 4315663 | 9.293493 |
| 100000 | Ordenado | 5.032747 | 4.862340–5.209893 | 1500006 | 1500006 | 3.771190 |
| 100000 | Invertido | 7.640348 | 7.208307–8.120589 | 2242927 | 2342908 | 3.139560 |

## Interpretación

Con 100000 enteros, los ordenados requieren 1500006 comparaciones frente a 4265179 en aleatorios. Es consistente con que los datos ordenados evitan desplazamientos, aunque se revisan todas las pasadas. El escenario invertido usa 2242927 comparaciones: menos que aleatorio. Por ello no representa automáticamente el peor caso.

De 10000 a 100000 datos aleatorios, el tamaño aumenta 10 veces y las comparaciones aproximadamente 15.98 veces. Es una observación de estos tamaños y esta semilla, no una prueba de Θ promedio. Los tiempos pequeños exhiben ruido: por ejemplo, 100 enteros ordenados tienen un máximo de 7.531874 ms. No se eliminaron mediciones. La mediana reduce la sensibilidad a valores aislados, pero tres repeticiones y dos calentamientos no eliminan JIT, planificación ni carga externa. Para un estudio más preciso usa más repeticiones y varias semillas en un equipo en reposo.

Char tiene muchos repetidos (A–Z), mientras las palabras tienen longitud 4–12. Las diferencias de tiempo entre tipos reflejan también distribución y costo del comparador. No comparar esos tiempos como si las entradas fueran idénticas. En el escenario Ordenado, los datos ya satisfacen el sentido elegido, incluso al pedir descendente. Invertido significa el sentido contrario.

## Ejemplo de diez números

| Salto completado | Estado | Comparaciones acumuladas | Escrituras acumuladas |
|---:|---|---:|---:|
| 5 | 23, 2, 1, 8, 7, 54, 12, 3, 19, 34 | 5 | 7 |
| 2 | 1, 2, 7, 3, 12, 8, 19, 34, 23, 54 | 19 | 22 |
| 1 | 1, 2, 3, 7, 8, 12, 19, 23, 34, 54 | 31 | 34 |

Resultado final: 31 comparaciones, 34 escrituras, 22 guardados temporales y cero swaps. El archivo ejemplo_10_pasos.json contiene los 98 estados producidos por el mismo código de la biblioteca. Los tiempos del ejemplo no se usan para inferir complejidad.
