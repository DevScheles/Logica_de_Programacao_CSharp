namespace Logica_de_Programacao
{
    partial class frmPooMetodo1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPooMetodo1));
            this.lblModelo = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblCombustivel = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.txtCombustivel = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.ListmodeloBox = new System.Windows.Forms.ListBox();
            this.listconsumoBox = new System.Windows.Forms.ListBox();
            this.listclassificacaoBox = new System.Windows.Forms.ListBox();
            this.lblModelo1 = new System.Windows.Forms.Label();
            this.lbConsumo = new System.Windows.Forms.Label();
            this.lblClassificacao = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.imageList2 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblModelo
            // 
            this.lblModelo.AutoSize = true;
            this.lblModelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelo.ForeColor = System.Drawing.Color.Transparent;
            this.lblModelo.Location = new System.Drawing.Point(443, 58);
            this.lblModelo.Name = "lblModelo";
            this.lblModelo.Size = new System.Drawing.Size(96, 29);
            this.lblModelo.TabIndex = 0;
            this.lblModelo.Text = "Modelo";
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDistancia.ForeColor = System.Drawing.Color.Transparent;
            this.lblDistancia.Location = new System.Drawing.Point(443, 117);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(118, 29);
            this.lblDistancia.TabIndex = 1;
            this.lblDistancia.Text = "Distancia";
            // 
            // lblCombustivel
            // 
            this.lblCombustivel.AutoSize = true;
            this.lblCombustivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCombustivel.ForeColor = System.Drawing.Color.Transparent;
            this.lblCombustivel.Location = new System.Drawing.Point(443, 176);
            this.lblCombustivel.Name = "lblCombustivel";
            this.lblCombustivel.Size = new System.Drawing.Size(154, 29);
            this.lblCombustivel.TabIndex = 1;
            this.lblCombustivel.Text = "Combustivel";
            // 
            // txtModelo
            // 
            this.txtModelo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModelo.Location = new System.Drawing.Point(640, 51);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(243, 36);
            this.txtModelo.TabIndex = 1;
            // 
            // txtDistancia
            // 
            this.txtDistancia.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDistancia.Location = new System.Drawing.Point(640, 110);
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(243, 36);
            this.txtDistancia.TabIndex = 2;
            // 
            // txtCombustivel
            // 
            this.txtCombustivel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCombustivel.Location = new System.Drawing.Point(640, 169);
            this.txtCombustivel.Name = "txtCombustivel";
            this.txtCombustivel.Size = new System.Drawing.Size(243, 36);
            this.txtCombustivel.TabIndex = 3;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.ForeColor = System.Drawing.Color.Black;
            this.btnCalcular.Location = new System.Drawing.Point(589, 276);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(185, 42);
            this.btnCalcular.TabIndex = 4;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // ListmodeloBox
            // 
            this.ListmodeloBox.FormattingEnabled = true;
            this.ListmodeloBox.ItemHeight = 16;
            this.ListmodeloBox.Location = new System.Drawing.Point(94, 446);
            this.ListmodeloBox.Name = "ListmodeloBox";
            this.ListmodeloBox.Size = new System.Drawing.Size(293, 196);
            this.ListmodeloBox.TabIndex = 4;
            // 
            // listconsumoBox
            // 
            this.listconsumoBox.FormattingEnabled = true;
            this.listconsumoBox.ItemHeight = 16;
            this.listconsumoBox.Location = new System.Drawing.Point(532, 446);
            this.listconsumoBox.Name = "listconsumoBox";
            this.listconsumoBox.Size = new System.Drawing.Size(301, 196);
            this.listconsumoBox.TabIndex = 4;
            // 
            // listclassificacaoBox
            // 
            this.listclassificacaoBox.FormattingEnabled = true;
            this.listclassificacaoBox.ItemHeight = 16;
            this.listclassificacaoBox.Location = new System.Drawing.Point(958, 446);
            this.listclassificacaoBox.Name = "listclassificacaoBox";
            this.listclassificacaoBox.Size = new System.Drawing.Size(333, 196);
            this.listclassificacaoBox.TabIndex = 4;
            // 
            // lblModelo1
            // 
            this.lblModelo1.AutoSize = true;
            this.lblModelo1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModelo1.ForeColor = System.Drawing.Color.Transparent;
            this.lblModelo1.Location = new System.Drawing.Point(89, 391);
            this.lblModelo1.Name = "lblModelo1";
            this.lblModelo1.Size = new System.Drawing.Size(96, 29);
            this.lblModelo1.TabIndex = 0;
            this.lblModelo1.Text = "Modelo";
            // 
            // lbConsumo
            // 
            this.lbConsumo.AutoSize = true;
            this.lbConsumo.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbConsumo.ForeColor = System.Drawing.Color.Transparent;
            this.lbConsumo.Location = new System.Drawing.Point(527, 391);
            this.lbConsumo.Name = "lbConsumo";
            this.lbConsumo.Size = new System.Drawing.Size(122, 29);
            this.lbConsumo.TabIndex = 1;
            this.lbConsumo.Text = "Consumo";
            // 
            // lblClassificacao
            // 
            this.lblClassificacao.AutoSize = true;
            this.lblClassificacao.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClassificacao.ForeColor = System.Drawing.Color.Transparent;
            this.lblClassificacao.Location = new System.Drawing.Point(953, 391);
            this.lblClassificacao.Name = "lblClassificacao";
            this.lblClassificacao.Size = new System.Drawing.Size(164, 29);
            this.lblClassificacao.TabIndex = 1;
            this.lblClassificacao.Text = "Classificação";
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // imageList2
            // 
            this.imageList2.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList2.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList2.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(44, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(230, 215);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 5;
            this.pictureBox1.TabStop = false;
            // 
            // frmPooMetodo1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.ClientSize = new System.Drawing.Size(1348, 692);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.listclassificacaoBox);
            this.Controls.Add(this.listconsumoBox);
            this.Controls.Add(this.ListmodeloBox);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txtCombustivel);
            this.Controls.Add(this.txtDistancia);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.lblClassificacao);
            this.Controls.Add(this.lblCombustivel);
            this.Controls.Add(this.lbConsumo);
            this.Controls.Add(this.lblDistancia);
            this.Controls.Add(this.lblModelo1);
            this.Controls.Add(this.lblModelo);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "frmPooMetodo1";
            this.Text = "frmPooMetodo1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Label lblCombustivel;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.TextBox txtCombustivel;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.ListBox ListmodeloBox;
        private System.Windows.Forms.ListBox listconsumoBox;
        private System.Windows.Forms.ListBox listclassificacaoBox;
        private System.Windows.Forms.Label lblModelo1;
        private System.Windows.Forms.Label lbConsumo;
        private System.Windows.Forms.Label lblClassificacao;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ImageList imageList2;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}