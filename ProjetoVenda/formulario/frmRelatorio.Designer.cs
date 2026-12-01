namespace ProjetoVenda.formulario
{
    partial class frmRelatorio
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
            BaixarRelatorio = new Button();
            txtMes = new TextBox();
            txtAno = new TextBox();
            SuspendLayout();
            // 
            // BaixarRelatorio
            // 
            BaixarRelatorio.Location = new Point(350, 276);
            BaixarRelatorio.Name = "BaixarRelatorio";
            BaixarRelatorio.Size = new Size(162, 85);
            BaixarRelatorio.TabIndex = 0;
            BaixarRelatorio.Text = "Baixar Relatorio";
            BaixarRelatorio.UseVisualStyleBackColor = true;
            BaixarRelatorio.Click += BaixarRelatorio_Click;
            // 
            // txtMes
            // 
            txtMes.Location = new Point(261, 168);
            txtMes.Name = "txtMes";
            txtMes.PlaceholderText = "Mês";
            txtMes.Size = new Size(94, 23);
            txtMes.TabIndex = 1;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(442, 162);
            txtAno.Name = "txtAno";
            txtAno.PlaceholderText = "Ano";
            txtAno.Size = new Size(84, 23);
            txtAno.TabIndex = 2;
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtAno);
            Controls.Add(txtMes);
            Controls.Add(BaixarRelatorio);
            Name = "frmRelatorio";
            Text = "frmRelatorio";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BaixarRelatorio;
        private TextBox txtMes;
        private TextBox txtAno;
    }
}