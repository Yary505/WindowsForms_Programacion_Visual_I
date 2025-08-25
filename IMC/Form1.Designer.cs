namespace IMC
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.botcalcular = new System.Windows.Forms.Button();
            this.CtAltura = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.CtPeso = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.botconta = new System.Windows.Forms.Button();
            this.Ctconta = new System.Windows.Forms.Label();
            this.Fahrenheit = new System.Windows.Forms.TabPage();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.btIniciar = new System.Windows.Forms.Button();
            this.tClave = new System.Windows.Forms.TextBox();
            this.tUsuario = new System.Windows.Forms.TextBox();
            this.xclave = new System.Windows.Forms.Label();
            this.xusuario = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.texFahrenheit = new System.Windows.Forms.TextBox();
            this.botonFahrenheit = new System.Windows.Forms.Button();
            this.celsius = new System.Windows.Forms.Label();
            this.texCelsius = new System.Windows.Forms.TextBox();
            this.botonCelsius = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.Fahrenheit.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.Fahrenheit);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 450);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.botcalcular);
            this.tabPage1.Controls.Add(this.CtAltura);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.CtPeso);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 424);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "IMC";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // botcalcular
            // 
            this.botcalcular.Location = new System.Drawing.Point(184, 159);
            this.botcalcular.Name = "botcalcular";
            this.botcalcular.Size = new System.Drawing.Size(75, 23);
            this.botcalcular.TabIndex = 4;
            this.botcalcular.Text = "Calcular IMC";
            this.botcalcular.UseVisualStyleBackColor = true;
            this.botcalcular.Click += new System.EventHandler(this.botcalcular_Click);
            // 
            // CtAltura
            // 
            this.CtAltura.Location = new System.Drawing.Point(98, 99);
            this.CtAltura.Name = "CtAltura";
            this.CtAltura.Size = new System.Drawing.Size(100, 20);
            this.CtAltura.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(43, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Altarura";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // CtPeso
            // 
            this.CtPeso.Location = new System.Drawing.Point(86, 46);
            this.CtPeso.Name = "CtPeso";
            this.CtPeso.Size = new System.Drawing.Size(100, 20);
            this.CtPeso.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Peso";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.botconta);
            this.tabPage2.Controls.Add(this.Ctconta);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 424);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "contador de clics";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // botconta
            // 
            this.botconta.Location = new System.Drawing.Point(68, 99);
            this.botconta.Name = "botconta";
            this.botconta.Size = new System.Drawing.Size(75, 23);
            this.botconta.TabIndex = 1;
            this.botconta.Text = "contador";
            this.botconta.UseVisualStyleBackColor = true;
            this.botconta.Click += new System.EventHandler(this.button1_Click);
            // 
            // Ctconta
            // 
            this.Ctconta.AutoSize = true;
            this.Ctconta.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ctconta.Location = new System.Drawing.Point(59, 57);
            this.Ctconta.Name = "Ctconta";
            this.Ctconta.Size = new System.Drawing.Size(93, 33);
            this.Ctconta.TabIndex = 0;
            this.Ctconta.Text = "label3";
            // 
            // Fahrenheit
            // 
            this.Fahrenheit.Controls.Add(this.botonCelsius);
            this.Fahrenheit.Controls.Add(this.texCelsius);
            this.Fahrenheit.Controls.Add(this.celsius);
            this.Fahrenheit.Controls.Add(this.botonFahrenheit);
            this.Fahrenheit.Controls.Add(this.texFahrenheit);
            this.Fahrenheit.Controls.Add(this.label3);
            this.Fahrenheit.Location = new System.Drawing.Point(4, 22);
            this.Fahrenheit.Name = "Fahrenheit";
            this.Fahrenheit.Size = new System.Drawing.Size(792, 424);
            this.Fahrenheit.TabIndex = 2;
            this.Fahrenheit.Text = "conversor de temperatura";
            this.Fahrenheit.UseVisualStyleBackColor = true;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.btIniciar);
            this.tabPage4.Controls.Add(this.tClave);
            this.tabPage4.Controls.Add(this.tUsuario);
            this.tabPage4.Controls.Add(this.xclave);
            this.tabPage4.Controls.Add(this.xusuario);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(792, 424);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Iniciar S";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // btIniciar
            // 
            this.btIniciar.Location = new System.Drawing.Point(228, 172);
            this.btIniciar.Name = "btIniciar";
            this.btIniciar.Size = new System.Drawing.Size(116, 23);
            this.btIniciar.TabIndex = 4;
            this.btIniciar.Text = "Iniciar Sesion";
            this.btIniciar.UseVisualStyleBackColor = true;
            this.btIniciar.Click += new System.EventHandler(this.btIniciar_Click);
            // 
            // tClave
            // 
            this.tClave.Location = new System.Drawing.Point(149, 125);
            this.tClave.Name = "tClave";
            this.tClave.Size = new System.Drawing.Size(100, 20);
            this.tClave.TabIndex = 3;
            // 
            // tUsuario
            // 
            this.tUsuario.Location = new System.Drawing.Point(148, 71);
            this.tUsuario.Name = "tUsuario";
            this.tUsuario.Size = new System.Drawing.Size(100, 20);
            this.tUsuario.TabIndex = 2;
            this.tUsuario.TextChanged += new System.EventHandler(this.tUsuario_TextChanged);
            // 
            // xclave
            // 
            this.xclave.AutoSize = true;
            this.xclave.Location = new System.Drawing.Point(108, 132);
            this.xclave.Name = "xclave";
            this.xclave.Size = new System.Drawing.Size(34, 13);
            this.xclave.TabIndex = 1;
            this.xclave.Text = "Clave";
            this.xclave.Click += new System.EventHandler(this.label4_Click);
            // 
            // xusuario
            // 
            this.xusuario.AutoSize = true;
            this.xusuario.Location = new System.Drawing.Point(99, 71);
            this.xusuario.Name = "xusuario";
            this.xusuario.Size = new System.Drawing.Size(43, 13);
            this.xusuario.TabIndex = 0;
            this.xusuario.Text = "Usuario";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(143, 43);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 0;
            this.label3.Text = "Fahrenheit";
            // 
            // texFahrenheit
            // 
            this.texFahrenheit.Location = new System.Drawing.Point(216, 43);
            this.texFahrenheit.Name = "texFahrenheit";
            this.texFahrenheit.Size = new System.Drawing.Size(100, 20);
            this.texFahrenheit.TabIndex = 1;
            // 
            // botonFahrenheit
            // 
            this.botonFahrenheit.Location = new System.Drawing.Point(340, 43);
            this.botonFahrenheit.Name = "botonFahrenheit";
            this.botonFahrenheit.Size = new System.Drawing.Size(75, 23);
            this.botonFahrenheit.TabIndex = 2;
            this.botonFahrenheit.Text = "°F a °C";
            this.botonFahrenheit.UseVisualStyleBackColor = true;
            this.botonFahrenheit.Click += new System.EventHandler(this.botonFahrenheit_Click);
            // 
            // celsius
            // 
            this.celsius.AutoSize = true;
            this.celsius.Location = new System.Drawing.Point(143, 114);
            this.celsius.Name = "celsius";
            this.celsius.Size = new System.Drawing.Size(40, 13);
            this.celsius.TabIndex = 3;
            this.celsius.Text = "Celsius";
            this.celsius.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // texCelsius
            // 
            this.texCelsius.Location = new System.Drawing.Point(189, 114);
            this.texCelsius.Name = "texCelsius";
            this.texCelsius.Size = new System.Drawing.Size(100, 20);
            this.texCelsius.TabIndex = 4;
            // 
            // botonCelsius
            // 
            this.botonCelsius.Location = new System.Drawing.Point(315, 114);
            this.botonCelsius.Name = "botonCelsius";
            this.botonCelsius.Size = new System.Drawing.Size(75, 23);
            this.botonCelsius.TabIndex = 5;
            this.botonCelsius.Text = "°C a °F";
            this.botonCelsius.UseVisualStyleBackColor = true;
            this.botonCelsius.Click += new System.EventHandler(this.botonCelsius_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.Fahrenheit.ResumeLayout(false);
            this.Fahrenheit.PerformLayout();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage Fahrenheit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox CtPeso;
        private System.Windows.Forms.Button botcalcular;
        private System.Windows.Forms.TextBox CtAltura;
        private System.Windows.Forms.Button botconta;
        private System.Windows.Forms.Label Ctconta;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.Button btIniciar;
        private System.Windows.Forms.TextBox tClave;
        private System.Windows.Forms.TextBox tUsuario;
        private System.Windows.Forms.Label xclave;
        private System.Windows.Forms.Label xusuario;
        private System.Windows.Forms.Button botonFahrenheit;
        private System.Windows.Forms.TextBox texFahrenheit;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label celsius;
        private System.Windows.Forms.Button botonCelsius;
        private System.Windows.Forms.TextBox texCelsius;
    }
}

