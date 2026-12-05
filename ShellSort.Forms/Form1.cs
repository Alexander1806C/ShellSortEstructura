using System.Globalization;
using System.Text;
using ShellSort.Core;
namespace ShellSort.Forms;

public partial class Form1 : Form
{
    private CancellationTokenSource? cancelacion;
    private ResultadoVista? resultado;
    private int pasoActual;
    private bool ocupado;
    private sealed record PasoVista(string[] Valores,int Salto,int Actual,int Insercion,int Senalada,
        string Guardado,bool TieneGuardado,bool Disponible,string Accion,string Explicacion,long Comparaciones,long Movimientos);
    private sealed record ResultadoVista(string[] Original,string[] Ordenado,Metricas Metricas,List<PasoVista> Pasos);
    public Form1()
    {
        InitializeComponent();
        selectorTipo.SelectedIndex=0;selectorSentido.SelectedIndex=0;selectorEscenario.SelectedIndex=0;
        entradaDatos.Text="23; 12; 1; 8; 34; 54; 2; 3; 19; 7";
    }
    private bool Descendente => selectorSentido.SelectedIndex==1;
    private string Tipo => selectorTipo.SelectedItem?.ToString() ?? "int";
    private void ActualizarEntrada(object? sender,EventArgs e)
    {
        if(ocupado)return;
        resultado=null;tablaResultados.Rows.Clear();pasoActual=0;
        etiquetaMetricas.Text="Datos pendientes de ordenar. La vista muestra como máximo 500 filas.";
        etiquetaPaso.Text="Traza opcional para conjuntos de hasta 30 datos.";
        botonAnterior.Enabled=false;botonSiguiente.Enabled=false;botonExportar.Enabled=false;
        panelTraza.Invalidate();
    }
    private void Agregar(object? sender,EventArgs e)
    {
        if(string.IsNullOrWhiteSpace(entradaDato.Text))return;
        entradaDatos.AppendText((entradaDatos.TextLength>0?Environment.NewLine:"")+entradaDato.Text.Trim());
        entradaDato.Clear();entradaDato.Focus();
    }
    private void TeclaEntrada(object? sender,KeyEventArgs e)
    {
        if(e.KeyCode==Keys.Enter){e.SuppressKeyPress=true;Agregar(sender,e);}
    }
    private void Limpiar(object? sender,EventArgs e){entradaDatos.Clear();entradaDato.Clear();}
    private async void Cargar(object? sender,EventArgs e)
    {
        using var dialogo=new OpenFileDialog{Filter="Texto delimitado (*.txt;*.csv)|*.txt;*.csv|Todos (*.*)|*.*"};
        if(dialogo.ShowDialog()!=DialogResult.OK)return;
        EstablecerOcupado(true);
        try
        {
            if(new FileInfo(dialogo.FileName).Length>20_000_000)throw new IOException("El archivo supera 20 MB.");
            string contenido=await File.ReadAllTextAsync(dialogo.FileName);
            if(!IsDisposed)entradaDatos.Text=contenido;
        }
        catch(Exception error){if(!IsDisposed)MessageBox.Show(error.Message,"No se pudo cargar");}
        finally{if(!IsDisposed){EstablecerOcupado(false);ActualizarEntrada(null,EventArgs.Empty);}}
    }
    private async void Generar(object? sender,EventArgs e)
    {
        int cantidad=(int)cantidadDatos.Value;string tipo=Tipo,escenario=selectorEscenario.Text;bool desc=Descendente;
        EstablecerOcupado(true);
        try
        {
            string texto=await Task.Run(()=>tipo switch {
                "int"=>GenerarTexto<int>(),"double"=>GenerarTexto<double>(),"decimal"=>GenerarTexto<decimal>(),
                "char"=>GenerarTexto<char>(),_=>GenerarTexto<string>()});
            if(!IsDisposed)entradaDatos.Text=texto;
            string GenerarTexto<T>()=>string.Join(Environment.NewLine,Datos.Generar<T>(cantidad,2026,escenario,desc).Select(Datos.Texto));
        }
        catch(Exception error){if(!IsDisposed)MessageBox.Show(error.Message,"Generación");}
        finally{if(!IsDisposed){EstablecerOcupado(false);ActualizarEntrada(null,EventArgs.Empty);}}
    }
    private async void Ordenar(object? sender,EventArgs e)
    {
        string texto=entradaDatos.Text,tipo=Tipo;bool desc=Descendente,traza=activarTraza.Checked;
        cancelacion?.Dispose();cancelacion=new CancellationTokenSource();var token=cancelacion.Token;
        EstablecerOcupado(true);botonCancelar.Enabled=true;
        try
        {
            ResultadoVista nuevo=await Task.Run(()=>tipo switch {
                "int"=>Procesar<int>(texto,desc,traza,token),"double"=>Procesar<double>(texto,desc,traza,token),
                "decimal"=>Procesar<decimal>(texto,desc,traza,token),"char"=>Procesar<char>(texto,desc,traza,token),
                _=>Procesar<string>(texto,desc,traza,token)},token);
            if(IsDisposed)return;
            resultado=nuevo;pasoActual=0;
            tablaResultados.Rows.Clear();
            for(int posicion=0;posicion<Math.Min(500,nuevo.Original.Length);posicion++)
                tablaResultados.Rows.Add(posicion,nuevo.Original[posicion],nuevo.Ordenado[posicion]);
            var m=nuevo.Metricas;
            etiquetaMetricas.Text=$"{nuevo.Original.Length:N0} datos | {m.Milisegundos:F4} ms | {m.Ticks:N0} ticks de Stopwatch\n"+
                $"Comparaciones: {m.Comparaciones:N0} | Movimientos (escrituras): {m.Movimientos:N0} | Swaps: 0 | Guardados: {m.GuardadosTemporales:N0}\n"+
                "Tiempo sin traza, carga ni dibujo. Tabla: primeras 500 filas. Exportar guarda el resultado completo.";
            MostrarPaso();
        }
        catch(OperationCanceledException){if(!IsDisposed)etiquetaMetricas.Text="Operación cancelada.";}
        catch(Exception error){if(!IsDisposed)MessageBox.Show(error.Message+"\nFormato: un dato por línea o separado por ;. Decimal con punto.","Revisa los datos");}
        finally{if(!IsDisposed){EstablecerOcupado(false);botonExportar.Enabled=resultado is not null;MostrarPaso();}}
    }
    private static ResultadoVista Procesar<T>(string texto,bool desc,bool traza,CancellationToken token)
    {
        T[] original=Datos.Leer<T>(texto),copia=(T[])original.Clone();
        Comparison<T> comparar=Datos.Comparacion<T>();
        // Calentamiento fuera del cronómetro de la medición que se muestra.
        OrdenadorShell.Ordenar((T[])original.Clone(),desc,comparar,cancelacion:token);
        Metricas metricas=OrdenadorShell.Ordenar(copia,desc,comparar,cancelacion:token);
        for(int posicion=1;posicion<copia.Length;posicion++)
        {
            int comparacion=comparar(copia[posicion-1],copia[posicion]);
            if(desc?comparacion<0:comparacion>0)throw new InvalidOperationException("El resultado no está ordenado.");
        }
        var pasos=new List<PasoVista>();
        if(traza && original.Length<=30)
            OrdenadorShell.Ordenar((T[])original.Clone(),desc,comparar,p=>pasos.Add(new PasoVista(
                p.Valores.Select(Datos.Texto).ToArray(),p.Salto,p.PosicionActual,p.PosicionInsercion,p.PosicionSenalada,
                p.TieneGuardado?Datos.Texto(p.NumeroGuardado):"",p.TieneGuardado,p.LugarDisponible,p.Accion,
                p.Explicacion,p.Comparaciones,p.Movimientos)),token);
        return new ResultadoVista(original.Select(Datos.Texto).ToArray(),copia.Select(Datos.Texto).ToArray(),metricas,pasos);
    }
    private void EstablecerOcupado(bool valor)
    {
        ocupado=valor;panelOpciones.Enabled=!valor;panelEntrada.Enabled=!valor;botonOrdenar.Enabled=!valor;
        botonCancelar.Enabled=false;botonExportar.Enabled=!valor && resultado is not null;
        botonAnterior.Enabled=false;botonSiguiente.Enabled=false;
    }
    private void Cancelar(object? sender,EventArgs e)=>cancelacion?.Cancel();
    private void Anterior(object? sender,EventArgs e){if(pasoActual>0)pasoActual--;MostrarPaso();}
    private void Siguiente(object? sender,EventArgs e){if(resultado is not null && pasoActual<resultado.Pasos.Count-1)pasoActual++;MostrarPaso();}
    private void MostrarPaso()
    {
        int cantidad=resultado?.Pasos.Count??0;
        botonAnterior.Enabled=!ocupado && pasoActual>0;
        botonSiguiente.Enabled=!ocupado && pasoActual<cantidad-1;
        etiquetaPaso.Text=cantidad==0?"Sin traza: actívala y usa hasta 30 datos. Las métricas siguen disponibles.":
            $"Paso {pasoActual+1}/{cantidad}: {resultado!.Pasos[pasoActual].Accion}. {resultado.Pasos[pasoActual].Explicacion}\n"+
            $"salto={resultado.Pasos[pasoActual].Salto}; posicionActual={resultado.Pasos[pasoActual].Actual}; posicionInsercion={resultado.Pasos[pasoActual].Insercion}; numeroGuardado={resultado.Pasos[pasoActual].Guardado}";
        panelTraza.Invalidate();
    }
    private void DibujarTraza(object? sender,PaintEventArgs e)
    {
        if(resultado is null || resultado.Pasos.Count==0)return;
        PasoVista paso=resultado.Pasos[pasoActual];
        int ancho=Math.Max(70,(panelTraza.ClientSize.Width-24)/10);
        using var borde=new Pen(Color.White,2);using var flecha=new Pen(Color.Gold,3);
        flecha.CustomEndCap=new System.Drawing.Drawing2D.AdjustableArrowCap(4,5);
        for(int posicion=0;posicion<paso.Valores.Length;posicion++)
        {
            int izquierda=12+(posicion%10)*ancho,arriba=24+(posicion/10)*76;
            var caja=new Rectangle(izquierda,arriba,ancho-10,46);
            using var relleno=new SolidBrush(posicion==paso.Insercion?Color.SeaGreen:posicion==paso.Senalada?Color.Firebrick:Color.FromArgb(50,59,69));
            e.Graphics.FillRectangle(relleno,caja);e.Graphics.DrawRectangle(borde,caja);
            string valor=paso.Disponible&&posicion==paso.Insercion?"—":paso.Valores[posicion];
            TextRenderer.DrawText(e.Graphics,valor,Font,caja,Color.White,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
            TextRenderer.DrawText(e.Graphics,$"[{posicion}]",Font,new Point(izquierda+4,arriba+47),Color.White);
            if(posicion==paso.Insercion || posicion==paso.Senalada)
                e.Graphics.DrawLine(flecha,izquierda+(ancho-10)/2,arriba-20,izquierda+(ancho-10)/2,arriba-3);
        }
    }
    private void Exportar(object? sender,EventArgs e)
    {
        if(resultado is null)return;
        using var dialogo=new SaveFileDialog{Filter="Texto (*.txt)|*.txt",FileName="ordenados.txt"};
        if(dialogo.ShowDialog()!=DialogResult.OK)return;
        try{File.WriteAllLines(dialogo.FileName,resultado.Ordenado,new UTF8Encoding(true));}
        catch(Exception error){MessageBox.Show(error.Message,"Exportación");}
    }
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        cancelacion?.Cancel();base.OnFormClosing(e);
    }
}
