
ClientePF clientePF = new ClientePF();
clientePF.telefone = "69 998078976";
clientePF.dataCadastro = "03/12/2025";
clientePF.nome = "João do teste";
clientePF.dataNascimento = "22/09/1989";
clientePF.cpf = "023.589.756-75";

Servico clienteServico = new Servico();
clienteServico.descricao = "Troca de óleo";
clienteServico.valorSugerido = 180;
clienteServico.tempoEstimado = "30 minutos";

OrdemServico ordemServico = new OrdemServico();
ordemServico.dataInicio = "03/12/2025";
ordemServico.status = "aberto";
ordemServico.porcentagemDesconto = 2;
ordemServico.cliente = clientePF;

ItemServico itemServico = new ItemServico();
itemServico.valorUnitario = 180;
itemServico.quantidade = 2;
itemServico.OrdemServico = ordemServico;
itemServico.servico = clienteServico;
ordemServico.itemServicoLista.Add(itemServico);

//calcula o valor final da ordem de serviço
ordemServico.CalcularValorFinal();
Console.WriteLine(ordemServico.valorFinalOrdem);