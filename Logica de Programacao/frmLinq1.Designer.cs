namespace Logica_de_Programacao
{
    partial class frmLinq1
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
            this.lblNumero = new System.Windows.Forms.Label();
            this.btnAdicionar = new System.Windows.Forms.Button();
            this.cbMarcaPesquisa = new System.Windows.Forms.ComboBox();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.listBoxAdidas = new System.Windows.Forms.ListBox();
            this.txtNumCalcado = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.listBoxNike = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTamanhoPesquisa = new System.Windows.Forms.TextBox();
            this.cbDirecao = new System.Windows.Forms.ComboBox();
            this.lblNike = new System.Windows.Forms.Label();
            this.lblAdidas = new System.Windows.Forms.Label();
            this.cbMarcaAdd = new System.Windows.Forms.ComboBox();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumero.Location = new System.Drawing.Point(238, 33);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(344, 29);
            this.lblNumero.TabIndex = 1;
            this.lblNumero.Text = "Informe Número do Calçado :";
            // 
            // btnAdicionar
            // 
            this.btnAdicionar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdicionar.Location = new System.Drawing.Point(243, 260);
            this.btnAdicionar.Name = "btnAdicionar";
            this.btnAdicionar.Size = new System.Drawing.Size(134, 48);
            this.btnAdicionar.TabIndex = 2;
            this.btnAdicionar.Text = "Adicionar";
            this.btnAdicionar.UseVisualStyleBackColor = true;
            this.btnAdicionar.Click += new System.EventHandler(this.btnAdicionar_Click);
            // 
            // cbMarcaPesquisa
            // 
            this.cbMarcaPesquisa.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMarcaPesquisa.FormattingEnabled = true;
            this.cbMarcaPesquisa.Items.AddRange(new object[] {
            "ADIDAS",
            "NIKE"});
            this.cbMarcaPesquisa.Location = new System.Drawing.Point(992, 87);
            this.cbMarcaPesquisa.Name = "cbMarcaPesquisa";
            this.cbMarcaPesquisa.Size = new System.Drawing.Size(223, 37);
            this.cbMarcaPesquisa.TabIndex = 3;
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(1221, 334);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(13, 4);
            this.checkedListBox1.TabIndex = 4;
            // 
            // listBoxAdidas
            // 
            this.listBoxAdidas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxAdidas.FormattingEnabled = true;
            this.listBoxAdidas.ItemHeight = 29;
            this.listBoxAdidas.Location = new System.Drawing.Point(243, 418);
            this.listBoxAdidas.Name = "listBoxAdidas";
            this.listBoxAdidas.Size = new System.Drawing.Size(195, 149);
            this.listBoxAdidas.TabIndex = 5;
            // 
            // txtNumCalcado
            // 
            this.txtNumCalcado.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumCalcado.Location = new System.Drawing.Point(243, 76);
            this.txtNumCalcado.Name = "txtNumCalcado";
            this.txtNumCalcado.Size = new System.Drawing.Size(339, 36);
            this.txtNumCalcado.TabIndex = 6;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarca.Location = new System.Drawing.Point(238, 151);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(224, 29);
            this.lblMarca.TabIndex = 1;
            this.lblMarca.Text = "Selecionar Marca :";
            // 
            // listBoxNike
            // 
            this.listBoxNike.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listBoxNike.FormattingEnabled = true;
            this.listBoxNike.ItemHeight = 29;
            this.listBoxNike.Location = new System.Drawing.Point(499, 418);
            this.listBoxNike.Name = "listBoxNike";
            this.listBoxNike.Size = new System.Drawing.Size(195, 149);
            this.listBoxNike.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(987, 44);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(244, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Selecione a Marca : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(987, 162);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(289, 29);
            this.label2.TabIndex = 1;
            this.label2.Text = "Pesquisar por tamanho :";
            // 
            // txtTamanhoPesquisa
            // 
            this.txtTamanhoPesquisa.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTamanhoPesquisa.Location = new System.Drawing.Point(992, 205);
            this.txtTamanhoPesquisa.Name = "txtTamanhoPesquisa";
            this.txtTamanhoPesquisa.Size = new System.Drawing.Size(223, 36);
            this.txtTamanhoPesquisa.TabIndex = 6;
            // 
            // cbDirecao
            // 
            this.cbDirecao.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbDirecao.FormattingEnabled = true;
            this.cbDirecao.Items.AddRange(new object[] {
            "ACIMA",
            "ABAIXO",
            "IGUAL"});
            this.cbDirecao.Location = new System.Drawing.Point(992, 301);
            this.cbDirecao.Name = "cbDirecao";
            this.cbDirecao.Size = new System.Drawing.Size(223, 37);
            this.cbDirecao.TabIndex = 3;
            // 
            // lblNike
            // 
            this.lblNike.AutoSize = true;
            this.lblNike.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNike.Location = new System.Drawing.Point(494, 375);
            this.lblNike.Name = "lblNike";
            this.lblNike.Size = new System.Drawing.Size(64, 29);
            this.lblNike.TabIndex = 1;
            this.lblNike.Text = "Nike";
            // 
            // lblAdidas
            // 
            this.lblAdidas.AutoSize = true;
            this.lblAdidas.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAdidas.Location = new System.Drawing.Point(238, 375);
            this.lblAdidas.Name = "lblAdidas";
            this.lblAdidas.Size = new System.Drawing.Size(91, 29);
            this.lblAdidas.TabIndex = 1;
            this.lblAdidas.Text = "Adidas";
            // 
            // cbMarcaAdd
            // 
            this.cbMarcaAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMarcaAdd.FormattingEnabled = true;
            this.cbMarcaAdd.Items.AddRange(new object[] {
            "ADIDAS",
            "NIKE"});
            this.cbMarcaAdd.Location = new System.Drawing.Point(243, 193);
            this.cbMarcaAdd.Name = "cbMarcaAdd";
            this.cbMarcaAdd.Size = new System.Drawing.Size(342, 37);
            this.cbMarcaAdd.TabIndex = 3;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.btnPesquisar.Location = new System.Drawing.Point(1030, 403);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(146, 43);
            this.btnPesquisar.TabIndex = 7;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = true;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // frmLinq1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1478, 631);
            this.Controls.Add(this.btnPesquisar);
            this.Controls.Add(this.txtTamanhoPesquisa);
            this.Controls.Add(this.txtNumCalcado);
            this.Controls.Add(this.listBoxNike);
            this.Controls.Add(this.listBoxAdidas);
            this.Controls.Add(this.checkedListBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbDirecao);
            this.Controls.Add(this.cbMarcaAdd);
            this.Controls.Add(this.cbMarcaPesquisa);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.btnAdicionar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblAdidas);
            this.Controls.Add(this.lblNike);
            this.Controls.Add(this.lblNumero);
            this.Name = "frmLinq1";
            this.Text = "frmLink1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Button btnAdicionar;
        private System.Windows.Forms.ComboBox cbMarcaPesquisa;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.ListBox listBoxAdidas;
        private System.Windows.Forms.TextBox txtNumCalcado;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.ListBox listBoxNike;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTamanhoPesquisa;
        private System.Windows.Forms.ComboBox cbDirecao;
        private System.Windows.Forms.Label lblNike;
        private System.Windows.Forms.Label lblAdidas;
        private System.Windows.Forms.ComboBox cbMarcaAdd;
        private System.Windows.Forms.Button btnPesquisar;
    }
}