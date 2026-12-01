using ProjetoVenda.controle;
using ProjetoVenda.controller;
using ProjetoVenda.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjetoVenda.formulario
{

    public partial class frmRelatorio : Form
    {
        private VendaControle vendaControle;
        private Relatorio relatorio;
        public frmRelatorio()
        {
            vendaControle = new VendaControle();
            relatorio = new Relatorio();
            InitializeComponent();
        }

        private void BaixarRelatorio_Click(object sender, EventArgs e)
        {
            int mes = Convert.ToInt32(this.txtMes.Text);
            int ano = Convert.ToInt32(this.txtAno.Text);
            try
            {
                List<Venda> lista = vendaControle.listarVendasMes(mes, ano);
                var documento = relatorio.gerarRelatorioMensal(lista);
                relatorio.salvarPdf(documento);
            }catch(Exception ex)
            {
                MessageBox.Show("Data invalida");
            }
            

        }
    }
}
