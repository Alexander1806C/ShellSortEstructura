#nullable enable
namespace ShellSort.Forms;
partial class Form1
{
    private System.ComponentModel.IContainer? components = null;
    protected override void Dispose(bool disposing) { if(disposing) components?.Dispose(); base.Dispose(disposing); }
    private void InitializeComponent()
    {
        distribucion = new TableLayoutPanel();
        panelOpciones = new FlowLayoutPanel();
        selectorTipo = new ComboBox();
        selectorSentido = new ComboBox();
        selectorEscenario = new ComboBox();
        cantidadDatos = new NumericUpDown();
        botonGenerar = new Button();
        activarTraza = new CheckBox();
        panelEntrada = new TableLayoutPanel();
        barraEntrada = new FlowLayoutPanel();
        entradaDato = new TextBox();
        botonAgregar = new Button();
        botonCargar = new Button();
        botonLimpiar = new Button();
        entradaDatos = new TextBox();
        barraAcciones = new FlowLayoutPanel();
        botonOrdenar = new Button();
        botonCancelar = new Button();
        botonExportar = new Button();
        botonAnterior = new Button();
        botonSiguiente = new Button();
        etiquetaMetricas = new Label();
        tablaResultados = new DataGridView();
        etiquetaPaso = new Label();
        panelTraza = new Panel();
        dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
        dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
        distribucion.SuspendLayout();
        panelOpciones.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)cantidadDatos).BeginInit();
        panelEntrada.SuspendLayout();
        barraEntrada.SuspendLayout();
        barraAcciones.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)tablaResultados).BeginInit();
        SuspendLayout();
        // 
        // distribucion
        // 
        distribucion.ColumnCount = 1;
        distribucion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        distribucion.Controls.Add(panelOpciones, 0, 0);
        distribucion.Controls.Add(panelEntrada, 0, 1);
        distribucion.Controls.Add(barraAcciones, 0, 2);
        distribucion.Controls.Add(etiquetaMetricas, 0, 3);
        distribucion.Controls.Add(tablaResultados, 0, 4);
        distribucion.Controls.Add(etiquetaPaso, 0, 5);
        distribucion.Controls.Add(panelTraza, 0, 6);
        distribucion.Dock = DockStyle.Fill;
        distribucion.Location = new Point(0, 0);
        distribucion.Name = "distribucion";
        distribucion.Padding = new Padding(12);
        distribucion.RowCount = 7;
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));
        distribucion.RowStyles.Add(new RowStyle(SizeType.Absolute, 256F));
        distribucion.Size = new Size(1220, 749);
        distribucion.TabIndex = 0;
        // 
        // panelOpciones
        // 
        panelOpciones.Controls.Add(selectorTipo);
        panelOpciones.Controls.Add(selectorSentido);
        panelOpciones.Controls.Add(selectorEscenario);
        panelOpciones.Controls.Add(cantidadDatos);
        panelOpciones.Controls.Add(botonGenerar);
        panelOpciones.Controls.Add(activarTraza);
        panelOpciones.Dock = DockStyle.Fill;
        panelOpciones.Location = new Point(15, 15);
        panelOpciones.Name = "panelOpciones";
        panelOpciones.Size = new Size(1190, 46);
        panelOpciones.TabIndex = 1;
        // 
        // selectorTipo
        // 
        selectorTipo.DropDownStyle = ComboBoxStyle.DropDownList;
        selectorTipo.Items.AddRange(new object[] { "int", "double", "decimal", "char", "string" });
        selectorTipo.Location = new Point(3, 3);
        selectorTipo.Name = "selectorTipo";
        selectorTipo.Size = new Size(100, 25);
        selectorTipo.TabIndex = 2;
        selectorTipo.SelectedIndexChanged += ActualizarEntrada;
        // 
        // selectorSentido
        // 
        selectorSentido.DropDownStyle = ComboBoxStyle.DropDownList;
        selectorSentido.Items.AddRange(new object[] { "Ascendente", "Descendente" });
        selectorSentido.Location = new Point(109, 3);
        selectorSentido.Name = "selectorSentido";
        selectorSentido.Size = new Size(135, 25);
        selectorSentido.TabIndex = 3;
        selectorSentido.SelectedIndexChanged += ActualizarEntrada;
        // 
        // selectorEscenario
        // 
        selectorEscenario.DropDownStyle = ComboBoxStyle.DropDownList;
        selectorEscenario.Items.AddRange(new object[] { "Aleatorio", "Ordenado", "Invertido", "Casi ordenado" });
        selectorEscenario.Location = new Point(250, 3);
        selectorEscenario.Name = "selectorEscenario";
        selectorEscenario.Size = new Size(145, 25);
        selectorEscenario.TabIndex = 4;
        // 
        // cantidadDatos
        // 
        cantidadDatos.Location = new Point(401, 3);
        cantidadDatos.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        cantidadDatos.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        cantidadDatos.Name = "cantidadDatos";
        cantidadDatos.Size = new Size(100, 25);
        cantidadDatos.TabIndex = 5;
        cantidadDatos.Value = new decimal(new int[] { 10, 0, 0, 0 });
        // 
        // botonGenerar
        // 
        botonGenerar.AutoSize = true;
        botonGenerar.Location = new Point(507, 3);
        botonGenerar.Name = "botonGenerar";
        botonGenerar.Size = new Size(75, 29);
        botonGenerar.TabIndex = 6;
        botonGenerar.Text = "Generar";
        botonGenerar.Click += Generar;
        // 
        // activarTraza
        // 
        activarTraza.AutoSize = true;
        activarTraza.Checked = true;
        activarTraza.CheckState = CheckState.Checked;
        activarTraza.Location = new Point(588, 3);
        activarTraza.Name = "activarTraza";
        activarTraza.Size = new Size(135, 23);
        activarTraza.TabIndex = 7;
        activarTraza.Text = "Traza (≤30 datos)";
        // 
        // panelEntrada
        // 
        panelEntrada.ColumnCount = 1;
        panelEntrada.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
        panelEntrada.Controls.Add(barraEntrada, 0, 0);
        panelEntrada.Controls.Add(entradaDatos, 0, 1);
        panelEntrada.Dock = DockStyle.Fill;
        panelEntrada.Location = new Point(15, 67);
        panelEntrada.Name = "panelEntrada";
        panelEntrada.RowCount = 2;
        panelEntrada.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
        panelEntrada.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        panelEntrada.Size = new Size(1190, 124);
        panelEntrada.TabIndex = 8;
        // 
        // barraEntrada
        // 
        barraEntrada.Controls.Add(entradaDato);
        barraEntrada.Controls.Add(botonAgregar);
        barraEntrada.Controls.Add(botonCargar);
        barraEntrada.Controls.Add(botonLimpiar);
        barraEntrada.Dock = DockStyle.Fill;
        barraEntrada.Location = new Point(3, 3);
        barraEntrada.Name = "barraEntrada";
        barraEntrada.Size = new Size(1184, 32);
        barraEntrada.TabIndex = 9;
        // 
        // entradaDato
        // 
        entradaDato.Location = new Point(3, 3);
        entradaDato.Name = "entradaDato";
        entradaDato.PlaceholderText = "Un dato y Agregar";
        entradaDato.Size = new Size(220, 25);
        entradaDato.TabIndex = 10;
        entradaDato.KeyDown += TeclaEntrada;
        // 
        // botonAgregar
        // 
        botonAgregar.AutoSize = true;
        botonAgregar.Location = new Point(229, 3);
        botonAgregar.Name = "botonAgregar";
        botonAgregar.Size = new Size(75, 29);
        botonAgregar.TabIndex = 11;
        botonAgregar.Text = "Agregar";
        botonAgregar.Click += Agregar;
        // 
        // botonCargar
        // 
        botonCargar.AutoSize = true;
        botonCargar.Location = new Point(310, 3);
        botonCargar.Name = "botonCargar";
        botonCargar.Size = new Size(108, 29);
        botonCargar.TabIndex = 12;
        botonCargar.Text = "Cargar archivo";
        botonCargar.Click += Cargar;
        // 
        // botonLimpiar
        // 
        botonLimpiar.AutoSize = true;
        botonLimpiar.Location = new Point(424, 3);
        botonLimpiar.Name = "botonLimpiar";
        botonLimpiar.Size = new Size(75, 29);
        botonLimpiar.TabIndex = 13;
        botonLimpiar.Text = "Limpiar";
        botonLimpiar.Click += Limpiar;
        // 
        // entradaDatos
        // 
        entradaDatos.Dock = DockStyle.Fill;
        entradaDatos.Location = new Point(3, 41);
        entradaDatos.MaxLength = 0;
        entradaDatos.Multiline = true;
        entradaDatos.Name = "entradaDatos";
        entradaDatos.PlaceholderText = "Un dato por línea o separado por ;. Decimales con punto.";
        entradaDatos.ScrollBars = ScrollBars.Vertical;
        entradaDatos.Size = new Size(1184, 80);
        entradaDatos.TabIndex = 14;
        entradaDatos.TextChanged += ActualizarEntrada;
        // 
        // barraAcciones
        // 
        barraAcciones.Controls.Add(botonOrdenar);
        barraAcciones.Controls.Add(botonCancelar);
        barraAcciones.Controls.Add(botonExportar);
        barraAcciones.Controls.Add(botonAnterior);
        barraAcciones.Controls.Add(botonSiguiente);
        barraAcciones.Dock = DockStyle.Fill;
        barraAcciones.Location = new Point(15, 197);
        barraAcciones.Name = "barraAcciones";
        barraAcciones.Size = new Size(1190, 38);
        barraAcciones.TabIndex = 15;
        // 
        // botonOrdenar
        // 
        botonOrdenar.AutoSize = true;
        botonOrdenar.Location = new Point(3, 3);
        botonOrdenar.Name = "botonOrdenar";
        botonOrdenar.Size = new Size(118, 29);
        botonOrdenar.TabIndex = 16;
        botonOrdenar.Text = "Ordenar / medir";
        botonOrdenar.Click += Ordenar;
        // 
        // botonCancelar
        // 
        botonCancelar.AutoSize = true;
        botonCancelar.Enabled = false;
        botonCancelar.Location = new Point(127, 3);
        botonCancelar.Name = "botonCancelar";
        botonCancelar.Size = new Size(75, 29);
        botonCancelar.TabIndex = 17;
        botonCancelar.Text = "Cancelar";
        botonCancelar.Click += Cancelar;
        // 
        // botonExportar
        // 
        botonExportar.AutoSize = true;
        botonExportar.Enabled = false;
        botonExportar.Location = new Point(208, 3);
        botonExportar.Name = "botonExportar";
        botonExportar.Size = new Size(75, 29);
        botonExportar.TabIndex = 18;
        botonExportar.Text = "Exportar";
        botonExportar.Click += Exportar;
        // 
        // botonAnterior
        // 
        botonAnterior.AutoSize = true;
        botonAnterior.Enabled = false;
        botonAnterior.Location = new Point(289, 3);
        botonAnterior.Name = "botonAnterior";
        botonAnterior.Size = new Size(75, 29);
        botonAnterior.TabIndex = 19;
        botonAnterior.Text = "Anterior";
        botonAnterior.Click += Anterior;
        // 
        // botonSiguiente
        // 
        botonSiguiente.AutoSize = true;
        botonSiguiente.Enabled = false;
        botonSiguiente.Location = new Point(370, 3);
        botonSiguiente.Name = "botonSiguiente";
        botonSiguiente.Size = new Size(108, 29);
        botonSiguiente.TabIndex = 20;
        botonSiguiente.Text = "Siguiente paso";
        botonSiguiente.Click += Siguiente;
        // 
        // etiquetaMetricas
        // 
        etiquetaMetricas.Dock = DockStyle.Fill;
        etiquetaMetricas.Location = new Point(15, 238);
        etiquetaMetricas.Name = "etiquetaMetricas";
        etiquetaMetricas.Size = new Size(1190, 84);
        etiquetaMetricas.TabIndex = 21;
        // 
        // tablaResultados
        // 
        tablaResultados.AllowUserToAddRows = false;
        tablaResultados.AllowUserToDeleteRows = false;
        tablaResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        tablaResultados.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3 });
        tablaResultados.Dock = DockStyle.Fill;
        tablaResultados.Location = new Point(15, 325);
        tablaResultados.Name = "tablaResultados";
        tablaResultados.ReadOnly = true;
        tablaResultados.RowHeadersVisible = false;
        tablaResultados.Size = new Size(1190, 87);
        tablaResultados.TabIndex = 22;
        // 
        // etiquetaPaso
        // 
        etiquetaPaso.Dock = DockStyle.Fill;
        etiquetaPaso.Location = new Point(15, 415);
        etiquetaPaso.Name = "etiquetaPaso";
        etiquetaPaso.Size = new Size(1190, 66);
        etiquetaPaso.TabIndex = 23;
        // 
        // panelTraza
        // 
        panelTraza.BackColor = Color.FromArgb(32, 36, 42);
        panelTraza.Dock = DockStyle.Fill;
        panelTraza.Location = new Point(15, 484);
        panelTraza.Name = "panelTraza";
        panelTraza.Size = new Size(1190, 250);
        panelTraza.TabIndex = 24;
        panelTraza.Paint += DibujarTraza;
        // 
        // dataGridViewTextBoxColumn1
        // 
        dataGridViewTextBoxColumn1.HeaderText = "Posición";
        dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
        dataGridViewTextBoxColumn1.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn2
        // 
        dataGridViewTextBoxColumn2.HeaderText = "Original";
        dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
        dataGridViewTextBoxColumn2.ReadOnly = true;
        // 
        // dataGridViewTextBoxColumn3
        // 
        dataGridViewTextBoxColumn3.HeaderText = "Ordenado";
        dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
        dataGridViewTextBoxColumn3.ReadOnly = true;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1220, 749);
        Controls.Add(distribucion);
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1100, 726);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Shell Sort | .NET 10 | laboratorio y métricas";
        distribucion.ResumeLayout(false);
        panelOpciones.ResumeLayout(false);
        panelOpciones.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)cantidadDatos).EndInit();
        panelEntrada.ResumeLayout(false);
        panelEntrada.PerformLayout();
        barraEntrada.ResumeLayout(false);
        barraEntrada.PerformLayout();
        barraAcciones.ResumeLayout(false);
        barraAcciones.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)tablaResultados).EndInit();
        ResumeLayout(false);
    }
    private TableLayoutPanel distribucion = null!;
    private FlowLayoutPanel panelOpciones = null!;
    private ComboBox selectorTipo = null!;
    private ComboBox selectorSentido = null!;
    private ComboBox selectorEscenario = null!;
    private NumericUpDown cantidadDatos = null!;
    private Button botonGenerar = null!;
    private CheckBox activarTraza = null!;
    private TableLayoutPanel panelEntrada = null!;
    private FlowLayoutPanel barraEntrada = null!;
    private TextBox entradaDato = null!;
    private Button botonAgregar = null!;
    private Button botonCargar = null!;
    private Button botonLimpiar = null!;
    private TextBox entradaDatos = null!;
    private FlowLayoutPanel barraAcciones = null!;
    private Button botonOrdenar = null!;
    private Button botonCancelar = null!;
    private Button botonExportar = null!;
    private Button botonAnterior = null!;
    private Button botonSiguiente = null!;
    private Label etiquetaMetricas = null!;
    private DataGridView tablaResultados = null!;
    private Label etiquetaPaso = null!;
    private Panel panelTraza = null!;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
}