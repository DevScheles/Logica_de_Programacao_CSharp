namespace Logica_de_Programacao
{
    partial class frmParImpar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblPar = new System.Windows.Forms.Label();
            this.lblImpar = new System.Windows.Forms.Label();
            this.lblContarImpares = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.btnContar = new System.Windows.Forms.Button();
            this.lblContarPares = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblPar
            // 
            this.lblPar.AutoSize = true;
            this.lblPar.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPar.ForeColor = System.Drawing.Color.White;
            this.lblPar.Location = new System.Drawing.Point(428, 129);
            this.lblPar.Name = "lblPar";
            this.lblPar.Size = new System.Drawing.Size(90, 52);
            this.lblPar.TabIndex = 0;
            this.lblPar.Text = "Par";
            // 
            // lblImpar
            // 
            this.lblImpar.AutoSize = true;
            this.lblImpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImpar.ForeColor = System.Drawing.Color.White;
            this.lblImpar.Location = new System.Drawing.Point(578, 129);
            this.lblImpar.Name = "lblImpar";
            this.lblImpar.Size = new System.Drawing.Size(134, 52);
            this.lblImpar.TabIndex = 1;
            this.lblImpar.Text = "Impar";
            // 
            // lblContarImpares
            // 
            this.lblContarImpares.AutoSize = true;
            this.lblContarImpares.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContarImpares.ForeColor = System.Drawing.Color.White;
            this.lblContarImpares.Location = new System.Drawing.Point(618, 191);
            this.lblContarImpares.Name = "lblContarImpares";
            this.lblContarImpares.Size = new System.Drawing.Size(46, 52);
            this.lblContarImpares.TabIndex = 1;
            this.lblContarImpares.Text = "0";
            // 
            // txtNumero
            // 
            this.txtNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumero.Location = new System.Drawing.Point(424, 290);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(275, 34);
            this.txtNumero.TabIndex = 2;
            // 
            // btnContar
            // 
            this.btnContar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnContar.Location = new System.Drawing.Point(511, 395);
            this.btnContar.Name = "btnContar";
            this.btnContar.Size = new System.Drawing.Size(132, 41);
            this.btnContar.TabIndex = 3;
            this.btnContar.Text = "Contar";
            this.btnContar.UseVisualStyleBackColor = true;
            this.btnContar.Click += new System.EventHandler(this.btnContar_Click);
            // 
            // lblContarPares
            // 
            this.lblContarPares.AutoSize = true;
            this.lblContarPares.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContarPares.ForeColor = System.Drawing.Color.White;
            this.lblContarPares.Location = new System.Drawing.Point(448, 191);
            this.lblContarPares.Name = "lblContarPares";
            this.lblContarPares.Size = new System.Drawing.Size(46, 52);
            this.lblContarPares.TabIndex = 0;
            this.lblContarPares.Text = "0";
            // 
            // frmParImpar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(1174, 616);
            this.Controls.Add(this.btnContar);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblContarImpares);
            this.Controls.Add(this.lblImpar);
            this.Controls.Add(this.lblContarPares);
            this.Controls.Add(this.lblPar);
            this.Name = "frmParImpar";
            this.Text = "frmParImpar";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPar;
        private System.Windows.Forms.Label lblImpar;
        private System.Windows.Forms.Label lblContarImpares;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Button btnContar;
        private System.Windows.Forms.Label lblContarPares;
    }
}