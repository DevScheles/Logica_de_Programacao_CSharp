namespace Logica_de_Programacao
{
    partial class frmListaExemplo2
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
            this.txtNumeros = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.lblNumeros = new System.Windows.Forms.Label();
            this.listImpares = new System.Windows.Forms.ListBox();
            this.listPares = new System.Windows.Forms.ListBox();
            this.lblImpares = new System.Windows.Forms.Label();
            this.lblPares = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtNumeros
            // 
            this.txtNumeros.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeros.Location = new System.Drawing.Point(398, 129);
            this.txtNumeros.Name = "txtNumeros";
            this.txtNumeros.Size = new System.Drawing.Size(179, 36);
            this.txtNumeros.TabIndex = 5;
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(398, 270);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(190, 52);
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Text = "Adicionar";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // lblNumeros
            // 
            this.lblNumeros.AutoSize = true;
            this.lblNumeros.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeros.Location = new System.Drawing.Point(212, 129);
            this.lblNumeros.Name = "lblNumeros";
            this.lblNumeros.Size = new System.Drawing.Size(123, 29);
            this.lblNumeros.TabIndex = 3;
            this.lblNumeros.Text = "Números:";
            // 
            // listImpares
            // 
            this.listImpares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listImpares.FormattingEnabled = true;
            this.listImpares.ItemHeight = 29;
            this.listImpares.Location = new System.Drawing.Point(288, 413);
            this.listImpares.Name = "listImpares";
            this.listImpares.Size = new System.Drawing.Size(188, 149);
            this.listImpares.TabIndex = 6;
            // 
            // listPares
            // 
            this.listPares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listPares.FormattingEnabled = true;
            this.listPares.ItemHeight = 29;
            this.listPares.Location = new System.Drawing.Point(566, 413);
            this.listPares.Name = "listPares";
            this.listPares.Size = new System.Drawing.Size(179, 149);
            this.listPares.TabIndex = 6;
            // 
            // lblImpares
            // 
            this.lblImpares.AutoSize = true;
            this.lblImpares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblImpares.Location = new System.Drawing.Point(312, 364);
            this.lblImpares.Name = "lblImpares";
            this.lblImpares.Size = new System.Drawing.Size(111, 29);
            this.lblImpares.TabIndex = 3;
            this.lblImpares.Text = "Impares:";
            // 
            // lblPares
            // 
            this.lblPares.AutoSize = true;
            this.lblPares.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPares.Location = new System.Drawing.Point(590, 353);
            this.lblPares.Name = "lblPares";
            this.lblPares.Size = new System.Drawing.Size(86, 29);
            this.lblPares.TabIndex = 3;
            this.lblPares.Text = "Pares:";
            // 
            // frmListaExemplo2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 669);
            this.Controls.Add(this.listPares);
            this.Controls.Add(this.listImpares);
            this.Controls.Add(this.txtNumeros);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblPares);
            this.Controls.Add(this.lblImpares);
            this.Controls.Add(this.lblNumeros);
            this.Name = "frmListaExemplo2";
            this.Text = "frmListaExemplo2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNumeros;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label lblNumeros;
        private System.Windows.Forms.ListBox listImpares;
        private System.Windows.Forms.ListBox listPares;
        private System.Windows.Forms.Label lblImpares;
        private System.Windows.Forms.Label lblPares;
    }
}