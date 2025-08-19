namespace Faixa_Etaria
{
    partial class frmAgeGroup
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
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnCalc = new System.Windows.Forms.Button();
            this.txtYearNow = new System.Windows.Forms.TextBox();
            this.txtYearBorn = new System.Windows.Forms.TextBox();
            this.lblYearNow = new System.Windows.Forms.Label();
            this.lblYearBorn = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.grpResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpResult
            // 
            this.grpResult.Controls.Add(this.lblResult);
            this.grpResult.Controls.Add(this.btnClose);
            this.grpResult.Controls.Add(this.btnClear);
            this.grpResult.Controls.Add(this.btnCalc);
            this.grpResult.Location = new System.Drawing.Point(27, 132);
            this.grpResult.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.grpResult.Name = "grpResult";
            this.grpResult.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.grpResult.Size = new System.Drawing.Size(852, 308);
            this.grpResult.TabIndex = 0;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Resultado";
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Century Schoolbook", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = global::Faixa_Etaria.Properties.Resources.cancel;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(625, 175);
            this.btnClose.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(154, 71);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "&Fechar";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Century Schoolbook", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Image = global::Faixa_Etaria.Properties.Resources.bin_closed;
            this.btnClear.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClear.Location = new System.Drawing.Point(316, 175);
            this.btnClear.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(154, 71);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "&Limpar";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnCalc
            // 
            this.btnCalc.Font = new System.Drawing.Font("Century Schoolbook", 18F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCalc.Image = global::Faixa_Etaria.Properties.Resources.calculator;
            this.btnCalc.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCalc.Location = new System.Drawing.Point(21, 175);
            this.btnCalc.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(154, 71);
            this.btnCalc.TabIndex = 0;
            this.btnCalc.Text = "&Calcular";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.btnCalc_Click);
            // 
            // txtYearNow
            // 
            this.txtYearNow.Location = new System.Drawing.Point(48, 78);
            this.txtYearNow.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.txtYearNow.Name = "txtYearNow";
            this.txtYearNow.Size = new System.Drawing.Size(304, 30);
            this.txtYearNow.TabIndex = 1;
            // 
            // txtYearBorn
            // 
            this.txtYearBorn.Location = new System.Drawing.Point(499, 78);
            this.txtYearBorn.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.txtYearBorn.Name = "txtYearBorn";
            this.txtYearBorn.Size = new System.Drawing.Size(320, 30);
            this.txtYearBorn.TabIndex = 2;
            // 
            // lblYearNow
            // 
            this.lblYearNow.AutoSize = true;
            this.lblYearNow.Location = new System.Drawing.Point(44, 50);
            this.lblYearNow.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblYearNow.Name = "lblYearNow";
            this.lblYearNow.Size = new System.Drawing.Size(195, 23);
            this.lblYearNow.TabIndex = 1;
            this.lblYearNow.Text = "Digite o Ano Atual!";
            // 
            // lblYearBorn
            // 
            this.lblYearBorn.AutoSize = true;
            this.lblYearBorn.Location = new System.Drawing.Point(495, 50);
            this.lblYearBorn.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.lblYearBorn.Name = "lblYearBorn";
            this.lblYearBorn.Size = new System.Drawing.Size(324, 23);
            this.lblYearBorn.TabIndex = 3;
            this.lblYearBorn.Text = "Digite o Ano de Seu Nascimento!";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(17, 79);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 23);
            this.lblResult.TabIndex = 3;
            // 
            // frmAgeGroup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.ClientSize = new System.Drawing.Size(905, 457);
            this.ControlBox = false;
            this.Controls.Add(this.lblYearBorn);
            this.Controls.Add(this.lblYearNow);
            this.Controls.Add(this.txtYearBorn);
            this.Controls.Add(this.txtYearNow);
            this.Controls.Add(this.grpResult);
            this.Font = new System.Drawing.Font("Century Schoolbook", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.Name = "frmAgeGroup";
            this.Text = "Classificação de Faixa Etária";
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.TextBox txtYearNow;
        private System.Windows.Forms.TextBox txtYearBorn;
        private System.Windows.Forms.Label lblYearNow;
        private System.Windows.Forms.Label lblYearBorn;
        private System.Windows.Forms.Label lblResult;
    }
}

