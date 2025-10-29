namespace Logica_de_Programacao
{
    partial class frmListGenerics1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListGenerics1));
            this.lblPratos = new System.Windows.Forms.Label();
            this.txtPratos = new System.Windows.Forms.TextBox();
            this.lblNomenclatura = new System.Windows.Forms.Label();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.listPratos = new System.Windows.Forms.ListBox();
            this.pictureBoxComida = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxComida)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPratos
            // 
            this.lblPratos.AutoSize = true;
            this.lblPratos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPratos.ForeColor = System.Drawing.Color.White;
            this.lblPratos.Location = new System.Drawing.Point(444, 126);
            this.lblPratos.Name = "lblPratos";
            this.lblPratos.Size = new System.Drawing.Size(206, 29);
            this.lblPratos.TabIndex = 0;
            this.lblPratos.Text = "Nome dos Pratos:";
            // 
            // txtPratos
            // 
            this.txtPratos.BackColor = System.Drawing.Color.Teal;
            this.txtPratos.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPratos.Location = new System.Drawing.Point(656, 126);
            this.txtPratos.Name = "txtPratos";
            this.txtPratos.Size = new System.Drawing.Size(198, 34);
            this.txtPratos.TabIndex = 1;
            // 
            // lblNomenclatura
            // 
            this.lblNomenclatura.AutoSize = true;
            this.lblNomenclatura.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNomenclatura.ForeColor = System.Drawing.Color.White;
            this.lblNomenclatura.Location = new System.Drawing.Point(12, 18);
            this.lblNomenclatura.Name = "lblNomenclatura";
            this.lblNomenclatura.Size = new System.Drawing.Size(347, 29);
            this.lblNomenclatura.TabIndex = 2;
            this.lblNomenclatura.Text = "RESTAURANTE BOCAMAFRA";
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdicionar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdicionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionar.Location = new System.Drawing.Point(599, 210);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(169, 53);
            this.btnAdicionar.TabIndex = 3;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // listPratos
            // 
            this.listPratos.BackColor = System.Drawing.Color.Teal;
            this.listPratos.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listPratos.FormattingEnabled = true;
            this.listPratos.ItemHeight = 25;
            this.listPratos.Location = new System.Drawing.Point(481, 347);
            this.listPratos.Name = "listPratos";
            this.listPratos.Size = new System.Drawing.Size(408, 329);
            this.listPratos.TabIndex = 4;
            // 
            // pictureBoxComida
            // 
            this.pictureBoxComida.Image = ((System.Drawing.Image)(resources.GetObject("pictureBoxComida.Image")));
            this.pictureBoxComida.Location = new System.Drawing.Point(920, -8);
            this.pictureBoxComida.Name = "pictureBoxComida";
            this.pictureBoxComida.Size = new System.Drawing.Size(466, 417);
            this.pictureBoxComida.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxComida.TabIndex = 5;
            this.pictureBoxComida.TabStop = false;
            // 
            // frmListGenerics1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Teal;
            this.ClientSize = new System.Drawing.Size(1375, 714);
            this.Controls.Add(this.pictureBoxComida);
            this.Controls.Add(this.listPratos);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.lblNomenclatura);
            this.Controls.Add(this.txtPratos);
            this.Controls.Add(this.lblPratos);
            this.Name = "frmListGenerics1";
            this.Text = "frmListGenerics1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxComida)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPratos;
        private System.Windows.Forms.TextBox txtPratos;
        private System.Windows.Forms.Label lblNomenclatura;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.ListBox listPratos;
        private System.Windows.Forms.PictureBox pictureBoxComida;
    }
}