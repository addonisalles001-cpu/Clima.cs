namespace Clima.cs
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTemperatura = new System.Windows.Forms.Label();
            this.txbTemperatura = new System.Windows.Forms.TextBox();
            this.pibResultado = new System.Windows.Forms.PictureBox();
            this.bxtVerificar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pibResultado)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTemperatura
            // 
            this.lblTemperatura.AutoSize = true;
            this.lblTemperatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTemperatura.Location = new System.Drawing.Point(155, 4);
            this.lblTemperatura.Name = "lblTemperatura";
            this.lblTemperatura.Size = new System.Drawing.Size(145, 25);
            this.lblTemperatura.TabIndex = 8;
            this.lblTemperatura.Text = "Temperatura";
            // 
            // txbTemperatura
            // 
            this.txbTemperatura.Location = new System.Drawing.Point(341, 10);
            this.txbTemperatura.Name = "txbTemperatura";
            this.txbTemperatura.Size = new System.Drawing.Size(222, 20);
            this.txbTemperatura.TabIndex = 7;
            // 
            // pibResultado
            // 
            this.pibResultado.Location = new System.Drawing.Point(260, 259);
            this.pibResultado.Name = "pibResultado";
            this.pibResultado.Size = new System.Drawing.Size(348, 162);
            this.pibResultado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pibResultado.TabIndex = 6;
            this.pibResultado.TabStop = false;
            // 
            // bxtVerificar
            // 
            this.bxtVerificar.BackColor = System.Drawing.Color.Silver;
            this.bxtVerificar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bxtVerificar.Location = new System.Drawing.Point(260, 136);
            this.bxtVerificar.Name = "bxtVerificar";
            this.bxtVerificar.Size = new System.Drawing.Size(386, 71);
            this.bxtVerificar.TabIndex = 5;
            this.bxtVerificar.Text = "Verificar";
            this.bxtVerificar.UseVisualStyleBackColor = false;
            this.bxtVerificar.Click += new System.EventHandler(this.bxtVerificar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblTemperatura);
            this.Controls.Add(this.txbTemperatura);
            this.Controls.Add(this.pibResultado);
            this.Controls.Add(this.bxtVerificar);
            this.Name = "Form1";
            this.Text = "Clima";
            ((System.ComponentModel.ISupportInitialize)(this.pibResultado)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTemperatura;
        private System.Windows.Forms.TextBox txbTemperatura;
        private System.Windows.Forms.PictureBox pibResultado;
        private System.Windows.Forms.Button bxtVerificar;
    }
}

