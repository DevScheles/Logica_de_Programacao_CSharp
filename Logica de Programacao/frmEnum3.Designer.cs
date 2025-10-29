namespace Logica_de_Programacao
{
    partial class frmEnum3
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
            this.rbCredito = new System.Windows.Forms.RadioButton();
            this.rbDebito = new System.Windows.Forms.RadioButton();
            this.txtValor = new System.Windows.Forms.TextBox();
            this.lblValor = new System.Windows.Forms.Label();
            this.rbPix = new System.Windows.Forms.RadioButton();
            this.rbBoleto = new System.Windows.Forms.RadioButton();
            this.lblDescrição = new System.Windows.Forms.Label();
            this.lblValorAtt = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // rbCredito
            // 
            this.rbCredito.AutoSize = true;
            this.rbCredito.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCredito.ForeColor = System.Drawing.Color.White;
            this.rbCredito.Location = new System.Drawing.Point(484, 335);
            this.rbCredito.Name = "rbCredito";
            this.rbCredito.Size = new System.Drawing.Size(186, 33);
            this.rbCredito.TabIndex = 1;
            this.rbCredito.TabStop = true;
            this.rbCredito.Text = "Credito: 1,5%";
            this.rbCredito.UseVisualStyleBackColor = true;
            // 
            // rbDebito
            // 
            this.rbDebito.AutoSize = true;
            this.rbDebito.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbDebito.ForeColor = System.Drawing.Color.White;
            this.rbDebito.Location = new System.Drawing.Point(485, 383);
            this.rbDebito.Name = "rbDebito";
            this.rbDebito.Size = new System.Drawing.Size(178, 33);
            this.rbDebito.TabIndex = 2;
            this.rbDebito.TabStop = true;
            this.rbDebito.Text = "Débito: 2,5%";
            this.rbDebito.UseVisualStyleBackColor = true;
            // 
            // txtValor
            // 
            this.txtValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtValor.Location = new System.Drawing.Point(717, 238);
            this.txtValor.Name = "txtValor";
            this.txtValor.Size = new System.Drawing.Size(211, 36);
            this.txtValor.TabIndex = 0;
            // 
            // lblValor
            // 
            this.lblValor.AutoSize = true;
            this.lblValor.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValor.ForeColor = System.Drawing.Color.White;
            this.lblValor.Location = new System.Drawing.Point(480, 241);
            this.lblValor.Name = "lblValor";
            this.lblValor.Size = new System.Drawing.Size(206, 29);
            this.lblValor.TabIndex = 3;
            this.lblValor.Text = "Valor do produto:";
            // 
            // rbPix
            // 
            this.rbPix.AutoSize = true;
            this.rbPix.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbPix.ForeColor = System.Drawing.Color.White;
            this.rbPix.Location = new System.Drawing.Point(484, 434);
            this.rbPix.Name = "rbPix";
            this.rbPix.Size = new System.Drawing.Size(119, 33);
            this.rbPix.TabIndex = 3;
            this.rbPix.TabStop = true;
            this.rbPix.Text = "Pix: 5%";
            this.rbPix.UseVisualStyleBackColor = true;
            // 
            // rbBoleto
            // 
            this.rbBoleto.AutoSize = true;
            this.rbBoleto.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbBoleto.ForeColor = System.Drawing.Color.White;
            this.rbBoleto.Location = new System.Drawing.Point(485, 482);
            this.rbBoleto.Name = "rbBoleto";
            this.rbBoleto.Size = new System.Drawing.Size(156, 33);
            this.rbBoleto.TabIndex = 4;
            this.rbBoleto.TabStop = true;
            this.rbBoleto.Text = "Boleto: 4%";
            this.rbBoleto.UseVisualStyleBackColor = true;
            // 
            // lblDescrição
            // 
            this.lblDescrição.AutoSize = true;
            this.lblDescrição.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescrição.ForeColor = System.Drawing.Color.White;
            this.lblDescrição.Location = new System.Drawing.Point(582, 70);
            this.lblDescrição.Name = "lblDescrição";
            this.lblDescrição.Size = new System.Drawing.Size(264, 29);
            this.lblDescrição.TabIndex = 3;
            this.lblDescrição.Text = "Escolha dos produtos:";
            // 
            // lblValorAtt
            // 
            this.lblValorAtt.AutoSize = true;
            this.lblValorAtt.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValorAtt.ForeColor = System.Drawing.Color.White;
            this.lblValorAtt.Location = new System.Drawing.Point(737, 387);
            this.lblValorAtt.Name = "lblValorAtt";
            this.lblValorAtt.Size = new System.Drawing.Size(249, 29);
            this.lblValorAtt.TabIndex = 3;
            this.lblValorAtt.Text = "Valor com Desconto:";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.ForeColor = System.Drawing.Color.White;
            this.lblResultado.Location = new System.Drawing.Point(1021, 387);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 29);
            this.lblResultado.TabIndex = 3;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(622, 575);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(114, 50);
            this.btnCalcular.TabIndex = 5;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // frmEnum3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Purple;
            this.ClientSize = new System.Drawing.Size(1436, 696);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.lblDescrição);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.lblValorAtt);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.txtValor);
            this.Controls.Add(this.rbBoleto);
            this.Controls.Add(this.rbPix);
            this.Controls.Add(this.rbDebito);
            this.Controls.Add(this.rbCredito);
            this.Name = "frmEnum3";
            this.Text = "frmEnum3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbCredito;
        private System.Windows.Forms.RadioButton rbDebito;
        private System.Windows.Forms.TextBox txtValor;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.RadioButton rbPix;
        private System.Windows.Forms.RadioButton rbBoleto;
        private System.Windows.Forms.Label lblDescrição;
        private System.Windows.Forms.Label lblValorAtt;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnCalcular;
    }
}