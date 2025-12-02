namespace Conjuntos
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtEntrada = new System.Windows.Forms.TextBox();
            this.txtRegistrado = new System.Windows.Forms.TextBox();
            this.btnAgregarReg = new System.Windows.Forms.Button();
            this.btnAgregarEnt = new System.Windows.Forms.Button();
            this.btnResultados = new System.Windows.Forms.Button();
            this.lstRegistrados = new System.Windows.Forms.ListBox();
            this.lstEntraron = new System.Windows.Forms.ListBox();
            this.lstResultados = new System.Windows.Forms.ListBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(359, 129);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(141, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Usuarios Registrados:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(359, 171);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Usuarios que Entraron:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(580, 302);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 22);
            this.label3.TabIndex = 2;
            this.label3.Text = "Resultados:";
            // 
            // txtEntrada
            // 
            this.txtEntrada.Location = new System.Drawing.Point(596, 168);
            this.txtEntrada.Name = "txtEntrada";
            this.txtEntrada.Size = new System.Drawing.Size(100, 22);
            this.txtEntrada.TabIndex = 3;
            // 
            // txtRegistrado
            // 
            this.txtRegistrado.Location = new System.Drawing.Point(596, 123);
            this.txtRegistrado.Name = "txtRegistrado";
            this.txtRegistrado.Size = new System.Drawing.Size(100, 22);
            this.txtRegistrado.TabIndex = 4;
            // 
            // btnAgregarReg
            // 
            this.btnAgregarReg.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnAgregarReg.Location = new System.Drawing.Point(759, 101);
            this.btnAgregarReg.Name = "btnAgregarReg";
            this.btnAgregarReg.Size = new System.Drawing.Size(206, 44);
            this.btnAgregarReg.TabIndex = 5;
            this.btnAgregarReg.Text = "Agregar Registrado";
            this.btnAgregarReg.UseVisualStyleBackColor = false;
            this.btnAgregarReg.Click += new System.EventHandler(this.btnAgregarReg_Click);
            // 
            // btnAgregarEnt
            // 
            this.btnAgregarEnt.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnAgregarEnt.Location = new System.Drawing.Point(759, 164);
            this.btnAgregarEnt.Name = "btnAgregarEnt";
            this.btnAgregarEnt.Size = new System.Drawing.Size(206, 31);
            this.btnAgregarEnt.TabIndex = 6;
            this.btnAgregarEnt.Text = "Agregar Entrada";
            this.btnAgregarEnt.UseVisualStyleBackColor = false;
            this.btnAgregarEnt.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnResultados
            // 
            this.btnResultados.BackColor = System.Drawing.Color.PaleTurquoise;
            this.btnResultados.Location = new System.Drawing.Point(557, 213);
            this.btnResultados.Name = "btnResultados";
            this.btnResultados.Size = new System.Drawing.Size(177, 74);
            this.btnResultados.TabIndex = 7;
            this.btnResultados.Text = "Mostrar Resultados";
            this.btnResultados.UseVisualStyleBackColor = false;
            this.btnResultados.Click += new System.EventHandler(this.btnResultados_Click);
            // 
            // lstRegistrados
            // 
            this.lstRegistrados.FormattingEnabled = true;
            this.lstRegistrados.ItemHeight = 16;
            this.lstRegistrados.Location = new System.Drawing.Point(172, 373);
            this.lstRegistrados.Name = "lstRegistrados";
            this.lstRegistrados.Size = new System.Drawing.Size(261, 228);
            this.lstRegistrados.TabIndex = 8;
            // 
            // lstEntraron
            // 
            this.lstEntraron.FormattingEnabled = true;
            this.lstEntraron.ItemHeight = 16;
            this.lstEntraron.Location = new System.Drawing.Point(519, 373);
            this.lstEntraron.Name = "lstEntraron";
            this.lstEntraron.Size = new System.Drawing.Size(266, 228);
            this.lstEntraron.TabIndex = 9;
            // 
            // lstResultados
            // 
            this.lstResultados.FormattingEnabled = true;
            this.lstResultados.ItemHeight = 16;
            this.lstResultados.Location = new System.Drawing.Point(878, 373);
            this.lstResultados.Name = "lstResultados";
            this.lstResultados.Size = new System.Drawing.Size(248, 228);
            this.lstResultados.TabIndex = 10;
            this.lstResultados.SelectedIndexChanged += new System.EventHandler(this.lstResultados_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(434, 27);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(378, 29);
            this.label4.TabIndex = 11;
            this.label4.Text = "Sistema de Control de Accesos";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1254, 624);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lstResultados);
            this.Controls.Add(this.lstEntraron);
            this.Controls.Add(this.lstRegistrados);
            this.Controls.Add(this.btnResultados);
            this.Controls.Add(this.btnAgregarEnt);
            this.Controls.Add(this.btnAgregarReg);
            this.Controls.Add(this.txtRegistrado);
            this.Controls.Add(this.txtEntrada);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEntrada;
        private System.Windows.Forms.TextBox txtRegistrado;
        private System.Windows.Forms.Button btnAgregarReg;
        private System.Windows.Forms.Button btnAgregarEnt;
        private System.Windows.Forms.Button btnResultados;
        private System.Windows.Forms.ListBox lstRegistrados;
        private System.Windows.Forms.ListBox lstEntraron;
        private System.Windows.Forms.ListBox lstResultados;
        private System.Windows.Forms.Label label4;
    }
}

