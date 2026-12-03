using System;
using System.Collections.Generic;
using System.Text;
using ProjetoVenda.model;
using ProjetoVenda.repository;



namespace ProjetoVenda.controller
{
    internal class VendaControle
    {
        FuncionarioControle funcionarioControle;
        VendaRepositorio vendaRepositorio;

        public VendaControle()
        {
            funcionarioControle = new FuncionarioControle();
            vendaRepositorio = new VendaRepositorio();
           
        }

        public bool cadVenda(List<Item> itens)
        {
            Funcionario? funcionario = funcionarioControle.usuarioAutenticado();
            if (funcionario == null)
            {
                throw new Exception("Usuario não autenticado");
            }
            int idFuncionario = funcionario.id_funcionario;
            Venda venda = new Venda 
            {
                id_funcionario = idFuncionario,
                itens = itens
            };

            vendaRepositorio.cadatrarVenda(venda);
            return true;
        }


        public List<Venda> listarVendasMes(int mes, int ano)
        {
            if (mes < 1 || mes > 12 || ano < 1)
            {
                throw new Exception("Mês inválido. O mês deve estar entre 1 e 12.");
            }
            return vendaRepositorio.listarVendasMes(mes, ano);
        }

    }
}
