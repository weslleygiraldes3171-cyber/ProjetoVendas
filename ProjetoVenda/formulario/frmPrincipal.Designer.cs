namespace ProjetoVenda.view
{
    partial class frmPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrincipal));
            bntCadFuncionario = new Button();
            btnCadProduto = new Button();
            label1 = new Label();
            lblFucnionario = new Label();
            panel1 = new Panel();
            btnRelatorio = new Button();
            btnUser = new Button();
            btnCadVenda = new Button();
            btnSaida = new Button();
            panel2 = new Panel();
            lblTitulo = new Label();
            painelPrincipal = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // bntCadFuncionario
            // 
            bntCadFuncionario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            bntCadFuncionario.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            bntCadFuncionario.Location = new Point(27, 137);
            bntCadFuncionario.Name = "bntCadFuncionario";
            bntCadFuncionario.Size = new Size(179, 65);
            bntCadFuncionario.TabIndex = 2;
            bntCadFuncionario.Text = "Cadastrar funcionario";
            bntCadFuncionario.UseVisualStyleBackColor = true;
            bntCadFuncionario.Click += bntCadFuncionario_Click;
            // 
            // btnCadProduto
            // 
            btnCadProduto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnCadProduto.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadProduto.Location = new Point(27, 208);
            btnCadProduto.Name = "btnCadProduto";
            btnCadProduto.Size = new Size(179, 65);
            btnCadProduto.TabIndex = 3;
            btnCadProduto.Text = "Cadastrar Produto";
            btnCadProduto.UseVisualStyleBackColor = true;
            btnCadProduto.Click += btnCadProduto_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(41, 34);
            label1.Name = "label1";
            label1.Size = new Size(144, 25);
            label1.TabIndex = 4;
            label1.Text = "Seja Bem Vindo";
            // 
            // lblFucnionario
            // 
            lblFucnionario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            lblFucnionario.AutoSize = true;
            lblFucnionario.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFucnionario.Location = new Point(27, 78);
            lblFucnionario.Name = "lblFucnionario";
            lblFucnionario.Size = new Size(165, 40);
            lblFucnionario.TabIndex = 5;
            lblFucnionario.Text = "Funcionario\r\n";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnRelatorio);
            panel1.Controls.Add(btnUser);
            panel1.Controls.Add(btnCadVenda);
            panel1.Controls.Add(btnCadProduto);
            panel1.Controls.Add(btnSaida);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(bntCadFuncionario);
            panel1.Controls.Add(lblFucnionario);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(223, 849);
            panel1.TabIndex = 6;
            // 
            // btnRelatorio
            // 
            btnRelatorio.Font = new Font("Segoe UI", 12F);
            btnRelatorio.Location = new Point(27, 421);
            btnRelatorio.Name = "btnRelatorio";
            btnRelatorio.Size = new Size(179, 65);
            btnRelatorio.TabIndex = 8;
            btnRelatorio.Text = "Relatorio";
            btnRelatorio.UseVisualStyleBackColor = true;
            btnRelatorio.Click += btnRelatorio_Click;
            // 
            // btnUser
            // 
            btnUser.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnUser.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUser.Location = new Point(27, 350);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(179, 65);
            btnUser.TabIndex = 7;
            btnUser.Text = "Perfil do Usuario";
            btnUser.UseVisualStyleBackColor = true;
            btnUser.Click += btnUser_Click;
            // 
            // btnCadVenda
            // 
            btnCadVenda.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnCadVenda.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCadVenda.Location = new Point(27, 279);
            btnCadVenda.Name = "btnCadVenda";
            btnCadVenda.Size = new Size(179, 65);
            btnCadVenda.TabIndex = 0;
            btnCadVenda.Text = "Cadastrar Venda";
            btnCadVenda.UseVisualStyleBackColor = true;
            btnCadVenda.Click += btnCadVenda_Click;
            // 
            // btnSaida
            // 
            btnSaida.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            btnSaida.Location = new Point(27, 577);
            btnSaida.Name = "btnSaida";
            btnSaida.Size = new Size(179, 32);
            btnSaida.TabIndex = 6;
            btnSaida.Text = "Sair";
            btnSaida.UseVisualStyleBackColor = true;
            btnSaida.Click += btnSaida_Click;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top;
            panel2.Controls.Add(lblTitulo);
            panel2.Location = new Point(223, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(887, 78);
            panel2.TabIndex = 7;
            // 
            // lblTitulo
            // 
            lblTitulo.Anchor = AnchorStyles.Top;
            lblTitulo.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(887, 78);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "titulo da tela ";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // painelPrincipal
            // 
            painelPrincipal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            painelPrincipal.Location = new Point(223, 78);
            painelPrincipal.Name = "painelPrincipal";
            painelPrincipal.Size = new Size(887, 771);
            painelPrincipal.TabIndex = 8;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(1110, 849);
            Controls.Add(painelPrincipal);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tela Principal";
            Load += frmPrincipal_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button bntCadFuncionario;
        private Button btnCadProduto;
        private Label label1;
        private Label lblFucnionario;
        private Panel panel1;
        private Panel panel2;
        private Panel painelPrincipal;
        private Button btnSaida;
        private Button btnUser;
        private Button btnCadVenda;
        private Label lblTitulo;
        private Button btnRelatorio;
    }
}