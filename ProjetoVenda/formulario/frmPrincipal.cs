using ProjetoVenda.controle;
using ProjetoVenda.controller;
using ProjetoVenda.formulario;
using ProjetoVenda.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.view
{
    public partial class frmPrincipal : Form
    {
        private Relatorio relatorio;
        private FuncionarioControle controller;
        private Funcionario funcionario;
        public frmPrincipal()
        {
            InitializeComponent();
            controller = new FuncionarioControle();
            Funcionario? funcionario = controller.usuarioAutenticado();
            string nome = (funcionario != null) ? funcionario.nome : " ";
            this.Text += $" - {nome}";
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

            bool adm = controller.userAdmin();
            if (adm)
            {
                this.bntCadFuncionario.Visible = false;
                this.btnRelatorio.Visible = false;
            }
        }
        private void exibirForms(Form forms)
        {
            while (painelPrincipal.Controls.Count > 0)
            {
                painelPrincipal.Controls[0].Dispose();
            }
            forms.TopLevel = false;
            forms.FormBorderStyle = FormBorderStyle.None;
            forms.Dock = DockStyle.Fill;

            this.lblTitulo.Text = forms.Text;

            painelPrincipal.Controls.Add(forms);
            forms.Show();
        }
        private void bntCadFuncionario_Click(object sender, EventArgs e)
        {
            frmCadastroFuncionario frm = new frmCadastroFuncionario();
            //frm.ShowDialog();
            exibirForms(frm);
        }

        private void btnCadProduto_Click(object sender, EventArgs e)
        {
            frmCadProduto frm = new frmCadProduto();
            //frm.ShowDialog();]
            exibirForms(frm);
        }

        private void btnSaida_Click(object sender, EventArgs e)
        {
            controller.sair();
            this.DialogResult = DialogResult.Retry;
            this.Dispose();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            frmPerfilUsuario frm = new frmPerfilUsuario();
            exibirForms(frm);
        }

        private void btnCadVenda_Click(object sender, EventArgs e)
        {
            frmVenda frm = new frmVenda();
            exibirForms(frm);
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            frmRelatorio frm = new frmRelatorio();
            exibirForms(frm);
        }
    }
}
