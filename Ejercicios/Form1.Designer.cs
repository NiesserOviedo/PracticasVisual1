namespace Ejercicios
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
            this.tabContol1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lblResultadoIMC = new System.Windows.Forms.Label();
            this.btnCalcularIMC = new System.Windows.Forms.Button();
            this.txtAltura = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPeso = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lblContador = new System.Windows.Forms.Label();
            this.btnContar = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTemp = new System.Windows.Forms.TextBox();
            this.cmbEscala = new System.Windows.Forms.ComboBox();
            this.btnConvertirTemp = new System.Windows.Forms.Button();
            this.lblResultadoTemp = new System.Windows.Forms.Label();
            this.tabContol1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabContol1
            // 
            this.tabContol1.Controls.Add(this.tabPage1);
            this.tabContol1.Controls.Add(this.tabPage2);
            this.tabContol1.Controls.Add(this.tabPage3);
            this.tabContol1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabContol1.Location = new System.Drawing.Point(0, 0);
            this.tabContol1.Name = "tabContol1";
            this.tabContol1.SelectedIndex = 0;
            this.tabContol1.Size = new System.Drawing.Size(800, 450);
            this.tabContol1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.lblResultadoIMC);
            this.tabPage1.Controls.Add(this.btnCalcularIMC);
            this.tabPage1.Controls.Add(this.txtAltura);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.txtPeso);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 421);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "IMC";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // lblResultadoIMC
            // 
            this.lblResultadoIMC.AutoSize = true;
            this.lblResultadoIMC.Location = new System.Drawing.Point(555, 232);
            this.lblResultadoIMC.Name = "lblResultadoIMC";
            this.lblResultadoIMC.Size = new System.Drawing.Size(69, 16);
            this.lblResultadoIMC.TabIndex = 5;
            this.lblResultadoIMC.Text = "Resultado";
            // 
            // btnCalcularIMC
            // 
            this.btnCalcularIMC.Location = new System.Drawing.Point(349, 218);
            this.btnCalcularIMC.Name = "btnCalcularIMC";
            this.btnCalcularIMC.Size = new System.Drawing.Size(84, 23);
            this.btnCalcularIMC.TabIndex = 4;
            this.btnCalcularIMC.Text = "Convertir";
            this.btnCalcularIMC.UseVisualStyleBackColor = true;
            this.btnCalcularIMC.Click += new System.EventHandler(this.btnCalcularIMC_Click);
            // 
            // txtAltura
            // 
            this.txtAltura.Location = new System.Drawing.Point(555, 91);
            this.txtAltura.Name = "txtAltura";
            this.txtAltura.Size = new System.Drawing.Size(100, 22);
            this.txtAltura.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(476, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Altura";
            // 
            // txtPeso
            // 
            this.txtPeso.Location = new System.Drawing.Point(204, 91);
            this.txtPeso.Name = "txtPeso";
            this.txtPeso.Size = new System.Drawing.Size(100, 22);
            this.txtPeso.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(141, 91);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(39, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Peso";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lblContador);
            this.tabPage2.Controls.Add(this.btnContar);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 421);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CONTADOR";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.Location = new System.Drawing.Point(344, 249);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(69, 16);
            this.lblContador.TabIndex = 1;
            this.lblContador.Text = "Resultado";
            // 
            // btnContar
            // 
            this.btnContar.Location = new System.Drawing.Point(310, 153);
            this.btnContar.Name = "btnContar";
            this.btnContar.Size = new System.Drawing.Size(104, 23);
            this.btnContar.TabIndex = 0;
            this.btnContar.Text = "Click aqui";
            this.btnContar.UseVisualStyleBackColor = true;
            this.btnContar.Click += new System.EventHandler(this.btnContar_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.lblResultadoTemp);
            this.tabPage3.Controls.Add(this.btnConvertirTemp);
            this.tabPage3.Controls.Add(this.cmbEscala);
            this.tabPage3.Controls.Add(this.txtTemp);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(792, 421);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "CONVERSOR";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(116, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Temperatura";
            // 
            // txtTemp
            // 
            this.txtTemp.Location = new System.Drawing.Point(224, 106);
            this.txtTemp.Name = "txtTemp";
            this.txtTemp.Size = new System.Drawing.Size(100, 22);
            this.txtTemp.TabIndex = 1;
            // 
            // cmbEscala
            // 
            this.cmbEscala.FormattingEnabled = true;
            this.cmbEscala.Items.AddRange(new object[] {
            "Celsius a Fahrenheit",
            "Fahrenheit a Celsius"});
            this.cmbEscala.Location = new System.Drawing.Point(359, 106);
            this.cmbEscala.Name = "cmbEscala";
            this.cmbEscala.Size = new System.Drawing.Size(209, 24);
            this.cmbEscala.TabIndex = 2;
            // 
            // btnConvertirTemp
            // 
            this.btnConvertirTemp.Location = new System.Drawing.Point(125, 221);
            this.btnConvertirTemp.Name = "btnConvertirTemp";
            this.btnConvertirTemp.Size = new System.Drawing.Size(119, 23);
            this.btnConvertirTemp.TabIndex = 3;
            this.btnConvertirTemp.Text = "CONVERTIR";
            this.btnConvertirTemp.UseVisualStyleBackColor = true;
            this.btnConvertirTemp.Click += new System.EventHandler(this.btnConvertirTemp_Click);
            // 
            // lblResultadoTemp
            // 
            this.lblResultadoTemp.AutoSize = true;
            this.lblResultadoTemp.Location = new System.Drawing.Point(373, 221);
            this.lblResultadoTemp.Name = "lblResultadoTemp";
            this.lblResultadoTemp.Size = new System.Drawing.Size(69, 16);
            this.lblResultadoTemp.TabIndex = 4;
            this.lblResultadoTemp.Text = "Resultado";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabContol1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabContol1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabContol1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Button btnCalcularIMC;
        private System.Windows.Forms.TextBox txtAltura;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPeso;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblResultadoIMC;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Button btnContar;
        private System.Windows.Forms.Label lblResultadoTemp;
        private System.Windows.Forms.Button btnConvertirTemp;
        private System.Windows.Forms.ComboBox cmbEscala;
        private System.Windows.Forms.TextBox txtTemp;
        private System.Windows.Forms.Label label3;
    }
}

