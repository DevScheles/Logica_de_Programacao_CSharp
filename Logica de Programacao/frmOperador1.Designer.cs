namespace Logica_de_Programacao
{
    partial class frmOperador1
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
            this.lblPriNum = new System.Windows.Forms.Label();
            this.lblSegNum = new System.Windows.Forms.Label();
            this.lblTerNum = new System.Windows.Forms.Label();
            this.lblQuaNum = new System.Windows.Forms.Label();
            this.lblQuiNum = new System.Windows.Forms.Label();
            this.txtPriNum = new System.Windows.Forms.TextBox();
            this.txtSegNum = new System.Windows.Forms.TextBox();
            this.txtTerNum = new System.Windows.Forms.TextBox();
            this.txtQuaNum = new System.Windows.Forms.TextBox();
            this.txtQuiNum = new System.Windows.Forms.TextBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblPriNum
            // 
            this.lblPriNum.AutoSize = true;
            this.lblPriNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPriNum.Location = new System.Drawing.Point(438, 144);
            this.lblPriNum.Name = "lblPriNum";
            this.lblPriNum.Size = new System.Drawing.Size(172, 25);
            this.lblPriNum.TabIndex = 0;
            this.lblPriNum.Text = "Primeiro Numero";
            // 
            // lblSegNum
            // 
            this.lblSegNum.AutoSize = true;
            this.lblSegNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSegNum.Location = new System.Drawing.Point(438, 226);
            this.lblSegNum.Name = "lblSegNum";
            this.lblSegNum.Size = new System.Drawing.Size(180, 25);
            this.lblSegNum.TabIndex = 0;
            this.lblSegNum.Text = "Segundo Numero";
            // 
            // lblTerNum
            // 
            this.lblTerNum.AutoSize = true;
            this.lblTerNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTerNum.Location = new System.Drawing.Point(438, 304);
            this.lblTerNum.Name = "lblTerNum";
            this.lblTerNum.Size = new System.Drawing.Size(173, 25);
            this.lblTerNum.TabIndex = 0;
            this.lblTerNum.Text = "Terceiro Numero";
            this.lblTerNum.Click += new System.EventHandler(this.lblTerNum_Click);
            // 
            // lblQuaNum
            // 
            this.lblQuaNum.AutoSize = true;
            this.lblQuaNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuaNum.Location = new System.Drawing.Point(438, 386);
            this.lblQuaNum.Name = "lblQuaNum";
            this.lblQuaNum.Size = new System.Drawing.Size(159, 25);
            this.lblQuaNum.TabIndex = 0;
            this.lblQuaNum.Text = "Quarto Numero";
            // 
            // lblQuiNum
            // 
            this.lblQuiNum.AutoSize = true;
            this.lblQuiNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuiNum.Location = new System.Drawing.Point(438, 469);
            this.lblQuiNum.Name = "lblQuiNum";
            this.lblQuiNum.Size = new System.Drawing.Size(157, 25);
            this.lblQuiNum.TabIndex = 0;
            this.lblQuiNum.Text = "Quinto Numero";
            // 
            // txtPriNum
            // 
            this.txtPriNum.AcceptsReturn = true;
            this.txtPriNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPriNum.Location = new System.Drawing.Point(635, 138);
            this.txtPriNum.Name = "txtPriNum";
            this.txtPriNum.Size = new System.Drawing.Size(173, 34);
            this.txtPriNum.TabIndex = 1;
            // 
            // txtSegNum
            // 
            this.txtSegNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSegNum.Location = new System.Drawing.Point(635, 220);
            this.txtSegNum.Name = "txtSegNum";
            this.txtSegNum.Size = new System.Drawing.Size(173, 34);
            this.txtSegNum.TabIndex = 2;
            // 
            // txtTerNum
            // 
            this.txtTerNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTerNum.Location = new System.Drawing.Point(635, 298);
            this.txtTerNum.Name = "txtTerNum";
            this.txtTerNum.Size = new System.Drawing.Size(173, 34);
            this.txtTerNum.TabIndex = 3;
            // 
            // txtQuaNum
            // 
            this.txtQuaNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuaNum.Location = new System.Drawing.Point(635, 380);
            this.txtQuaNum.Name = "txtQuaNum";
            this.txtQuaNum.Size = new System.Drawing.Size(173, 34);
            this.txtQuaNum.TabIndex = 4;
            this.txtQuaNum.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // txtQuiNum
            // 
            this.txtQuiNum.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuiNum.Location = new System.Drawing.Point(635, 463);
            this.txtQuiNum.Name = "txtQuiNum";
            this.txtQuiNum.Size = new System.Drawing.Size(173, 34);
            this.txtQuiNum.TabIndex = 5;
            this.txtQuiNum.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalcular.Location = new System.Drawing.Point(502, 610);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(116, 36);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultado.Location = new System.Drawing.Point(974, 300);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(0, 32);
            this.lblResultado.TabIndex = 3;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnLimpar.Location = new System.Drawing.Point(718, 610);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(117, 36);
            this.btnLimpar.TabIndex = 4;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // frmOperador1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(1509, 755);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.txtQuiNum);
            this.Controls.Add(this.txtQuaNum);
            this.Controls.Add(this.txtTerNum);
            this.Controls.Add(this.txtSegNum);
            this.Controls.Add(this.txtPriNum);
            this.Controls.Add(this.lblQuiNum);
            this.Controls.Add(this.lblQuaNum);
            this.Controls.Add(this.lblSegNum);
            this.Controls.Add(this.lblTerNum);
            this.Controls.Add(this.lblPriNum);
            this.Name = "frmOperador1";
            this.Text = "frmOperador1";
            this.Load += new System.EventHandler(this.frmOperador1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPriNum;
        private System.Windows.Forms.Label lblSegNum;
        private System.Windows.Forms.Label lblTerNum;
        private System.Windows.Forms.Label lblQuaNum;
        private System.Windows.Forms.Label lblQuiNum;
        private System.Windows.Forms.TextBox txtPriNum;
        private System.Windows.Forms.TextBox txtSegNum;
        private System.Windows.Forms.TextBox txtTerNum;
        private System.Windows.Forms.TextBox txtQuaNum;
        private System.Windows.Forms.TextBox txtQuiNum;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Button btnLimpar;
    }
}