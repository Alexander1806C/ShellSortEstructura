# Verificación visual antes de grabar

La compilación fue verificada desde Linux. Esta lista debe ejecutarse realmente en Windows; no se presenta como prueba ya realizada.

1. Abre Form1 en diseñador y ejecuta. Redimensiona la ventana y comprueba que se ven los botones y la zona de pasos.
2. Ordena los diez enteros iniciales. Ascendente esperado: 1,2,3,7,8,12,19,23,34,54. Contadores: 31 comparaciones, 34 escrituras, 22 guardados, cero swaps. Recorre los 98 estados.
3. Cambia a descendente: 54,34,23,19,12,8,7,3,2,1. Los contadores pueden cambiar.
4. Carga cada archivo de Ejemplos con su tipo correspondiente y prueba ambos sentidos. Double/decimal: punto decimal. Char: A..Z por código. String: ordinal.
5. Agrega negativos y repetidos. Prueba entrada vacía, texto en int, dos letras en char y NaN en double. Debe mostrar un mensaje de formato, sin cerrar la app.
6. Genera 100000 números aleatorios. Ordena con traza marcada: debe medir sin traza y mostrar 500 filas. Exporta y comprueba que hay 100000 líneas.
7. Durante una operación suficientemente larga, pulsa Cancelar. Debe recuperar controles. La cancelación puede no llegar a observarse si ya terminó.
8. Carga TXT, genera ordenados e invertidos y cambia de sentido. Verifica que al modificar entrada se limpia el resultado anterior.
9. Ejecuta las pruebas con EjecutarPruebas.cmd y el benchmark en Release. Captura en video los resultados reales del equipo Windows.
