using ProjetoVenda.model;
using ProjetoVenda.repository;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection.Emit;
using System.Text;


namespace ProjetoVenda.controle
{
    internal class Relatorio
    {
        public void salvarPdf(Document documento)
        {
            // pasta temporaria da máquina
            string pasta = Path.GetTempPath();

            // nome do pdf com a chave UUID
            string nomeArquivo = $"doc_{Guid.NewGuid()}.pdf";

            // A combinação da pasta com o arquvio do local
            string caminho = Path.Combine(pasta, nomeArquivo);

            documento.GeneratePdf(caminho);

            // essa etapa ele já abri o arquivo automaticamente
            Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true

            });
        }
        
        public Document gerarNota(List<Item> itens)
        {
            DateTime data = DateTime.Now;

            DateTime dataInicial = itens.Min(venda  => venda.data_registro);
            DateTime dataFinal = itens.Max(venda => venda.data_registro);

            // um documento em que o conteúodo é igual a vazio
            var documento = Document.Create(conteudo =>
            { //criando o conteudo

                conteudo.Page(pagina =>
                {
                    pagina.Size(PageSizes.A6);
                    pagina.PageColor(QuestPDF.Infrastructure.Color.FromHex("f7f7c7"));
                    pagina.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                    pagina.DefaultTextStyle(fonte => fonte.FontSize(6));

                    //repete em toda pagina
                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().AlignCenter().Text("Mercadinho da Cristina").SemiBold().FontSize(15);
                        coluna.Item().PaddingBottom(6).AlignCenter().Text("CNPJ: 00.000.000./0000-00").SemiBold().FontSize(7.5f);
                        coluna.Item().PaddingBottom(6).AlignCenter().Text(@"Endereço: Rua Florinda de Alves, N°1540
Votorantim/SP - CEP: 00000-00").FontSize(5.5f);
                        coluna.Item().PaddingBottom(6).LineHorizontal(1f);
                        coluna.Item().AlignCenter().Text("CUPOM DE VENDA").FontSize(10);
                        coluna.Item().PaddingBottom(8);
                        coluna.Item().LineHorizontal(0.5f);

                    });



                    // conteúdo principal
                    pagina.Content().Column(coluna =>
                    { //criando conteúdo
                        coluna.Item().Row(linha =>
                        {
                            //cabeçalho dos itens
                            linha.ConstantItem(20).Text("ITEM").FontSize(6);
                            linha.RelativeItem(2).Text("DESCRIÇÃO").FontSize(6);
                            linha.RelativeItem().Text("QTD").FontSize(6).AlignRight();
                            linha.RelativeItem().Text("PREÇO").FontSize(6).AlignRight();
                            linha.RelativeItem().Text("TOTAL").FontSize(6).AlignRight();

                        });
                        coluna.Item().PaddingBottom(3).LineHorizontal(0.5f);
                        // os itens descritos


                        for (int i = 0; i < itens.Count; i++)
                        {
                            Item item = itens[i];

                            coluna.Item().Row(linha =>
                            {
                                linha.ConstantItem(20).Text($"{i + 1}").FontSize(6);
                                linha.RelativeItem(2).Text(item.nomeProduto).FontSize(6);
                                linha.RelativeItem().AlignRight().Text($"{item.quantidade}").ToString();
                                linha.RelativeItem().AlignRight().Text($"{item.precoReal:C2}").ToString();
                                linha.RelativeItem().AlignRight().Text($"{item.subTotal:C2}").ToString();


                            });
                        }
                        coluna.Item().PaddingBottom(3).LineHorizontal(0.5f);
                        coluna.Item().Row(linha =>
                        {
                            decimal total = itens.Sum(i => i.subTotal);
                            linha.RelativeItem().Text("Total").FontSize(6);
                            linha.RelativeItem().AlignRight().Text($"{total:C2}").ToString();


                        });

                    });
                    //repete em toda pagina
                    // Rodapé
                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().LineHorizontal(0.5f);
                        coluna.Item().Text($"DATA: {data:dd/MM/yyyy HH:mm:ss}").FontSize(5).Bold();
                        coluna.Item().AlignCenter().Text("Mercadinho da Cristina agradece sua compra, volte sempre!").FontSize(6).Italic();
                    });
                });


            });

            return documento;
        }
        


        private void resumo(IContainer conteudo, List<Venda> ListaDeVendas)
        {
            int quantidadeDeVenda = ListaDeVendas.Count();
            Venda? maiorVenda = ListaDeVendas.OrderByDescending(venda=>venda.total).FirstOrDefault();
            Venda? menorVenda = ListaDeVendas.OrderBy(venda => venda.total).FirstOrDefault();
            conteudo.Column(coluna =>
            {
                coluna.Item().PaddingTop(20)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Resumo Geral");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Maior venda {maiorVenda.total:c2}");
                    linha.RelativeItem().Text($"Menor venda {menorVenda.total:c2}");
                    linha.RelativeItem().Text($"Total de vendas: {quantidadeDeVenda}");
                });
            }
                );
            }
        
        
        private void rankFuncionario(IContainer conteudo, List<Venda> ListaDeVendas)
        {
            var funcionario = ListaDeVendas.GroupBy(venda => new
            {
                venda.id_funcionario,
                venda.nomeFuncionario
            }).Select(grupo => new
            {
                id_funcionario = grupo.Key.id_funcionario,
                nome = grupo.Key.nomeFuncionario,
                quantidade = grupo.Count(),
                total = grupo.Sum(venda => venda.total)
            }).OrderByDescending(funcionario => funcionario.total).ToList();
           conteudo.Column(coluna =>
            { 
                coluna.Item().PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Ranking dos Funcionario");

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(20);
                        coluna.ConstantColumn(30);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("id");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("QTD");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int pos = 1;
                    foreach (var funcionario in funcionario)
                    {
                        tabela.Cell().Text($"{pos}º");
                        tabela.Cell().Text($"{funcionario.id_funcionario}");
                        tabela.Cell().Text($"{funcionario.nome}");
                        tabela.Cell().Text($"{funcionario.quantidade}");
                        tabela.Cell().Text($"{funcionario.total:C2}").AlignRight();
                        pos++;
                    }
                });
            });
        }
        
        
        private void rankProdutos(IContainer conteudo, List<Venda> ListaDeVendas)
        {
            var produtos = ListaDeVendas.SelectMany(venda =>
                venda.itens.Select(item => new
                {
                    venda = venda,
                    item = item
                })
             ).GroupBy(registro => new
             {
                 registro.item.cod_produto,
                 registro.item.nomeProduto,
                 registro.item.marca

             }).Select(grupo => new
             {
                 codigo = grupo.Key.cod_produto,
                 nome = grupo.Key.nomeProduto,
                 marca = grupo.Key.marca,
                 quantidade = grupo.Sum(i => i.item.quantidade),
                 quantidadeVendas = grupo.Select(v => v.venda.cod_venda).Distinct().Count(),
                 total = grupo.Sum(v => v.item.subTotal)
             }).OrderByDescending(produto => produto.total).ToList();
            conteudo.Column(coluna =>
            {
                coluna.Item().PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Ranking dos Funcionario");

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(20);
                        coluna.ConstantColumn(30);
                        coluna.RelativeColumn(2);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("cod");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Marca");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("QTD");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Vendas");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int pos = 1;
                    foreach (var produto in produtos)
                    {
                        tabela.Cell().Text($"{pos}º");
                        tabela.Cell().Text($"{produto.codigo}");
                        tabela.Cell().Text($"{produto.nome}");
                        tabela.Cell().Text($"{produto.marca}");
                        tabela.Cell().Text($"{produto.quantidade}");
                        tabela.Cell().Text($"{produto.quantidadeVendas}");
                        tabela.Cell().Text($"{produto.total:C2}").AlignRight();
                        pos++;
                    }
                });
            });
        }
        
        
        private void demonstratrivo(IContainer conteudo, List<Venda> ListaDeVendas)
        {
            decimal totalVendido = ListaDeVendas.Sum(venda => venda.total); 
            decimal taxa = 0.04m; 
            decimal imposto = (totalVendido * taxa);

            //CMV - CUSTO DE MERCADORIA VENDIDA
            decimal custoMercadoriaVendida = 0.24m;
            decimal custoMercadoria = (custoMercadoriaVendida * totalVendido - totalVendido);


            conteudo.Column(coluna =>
            {
                coluna.Item()
                .Background(Colors.LightBlue.Darken1)
                .Padding(8)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("Demonstrativo de Vendas");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Faturamento").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{totalVendido:C2}").AlignRight().FontSize(16).Bold();
                }); coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($" Imposto: {taxa * 100}%").FontSize(16);
                    linha.RelativeItem().Text($"{imposto:C2}").AlignRight().FontSize(16);
                }); coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($" Receita Líquida").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{totalVendido - imposto:C2}").AlignRight().FontSize(16);
                }); coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($" Custo de Mercadoria vendida").FontSize(16);
                    linha.RelativeItem().Text($"{custoMercadoria:C2}").AlignRight().FontSize(16);
                }); coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($" Lucro Bruto").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{(totalVendido - imposto) + custoMercadoria:C2}").AlignRight().FontSize(16);
                });
            });
        }

        public Document gerarRelatorioMensal(List<Venda> listaDeVendas)
        {
            DateTime data = DateTime.Now;
            int quantidadeDeVendas = listaDeVendas.Count();
            DateTime dataInicial = (quantidadeDeVendas < 1) ? data : listaDeVendas.Min(venda => venda.registro);
            DateTime dataFinal = (quantidadeDeVendas < 1) ? data : listaDeVendas.Max(venda => venda.registro);
            

            var documento = Document.Create(conteudo =>
            {
                conteudo.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(10);
                    pagina.DefaultTextStyle(estilo => estilo.FontSize(12));

                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().Text("Sonho de Chocolate");
                        coluna.Item().Text("CNPJ: 48.273.915/0001-05");

                    });

                    pagina.Content().Column(coluna =>
                    {
                        // chamar as funcoes aqui
                        if (quantidadeDeVendas < 1)
                        {
                            coluna.Item().Text("Não ha registro de Vendas");
                        }
                        
                        coluna.Item().Element(conteudo => resumo( conteudo, listaDeVendas));
                        coluna.Item().Element(conteudo => rankFuncionario(conteudo, listaDeVendas));
                        coluna.Item().Element(conteudo => rankProdutos(conteudo,listaDeVendas));
                        coluna.Item().Element(conteudo => demonstratrivo(conteudo, listaDeVendas));
                        
                    });

                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem().Text($"{data:dd/MM/yyyy HH:mm:ss}");
                            linha.RelativeItem().Text(texto =>
                            {
                                texto.Span("Pagina");
                                texto.CurrentPageNumber();
                                texto.Span(" de ");
                                texto.TotalPages();

                            });
                        });
                    });


                });

            });

            return documento;
        }


    }
}
