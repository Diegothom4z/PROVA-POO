
//responsavel por controlar os serviços que são executados.
public class OrdemServico
{
    public int id;
    public string dataInicio;
    public string status;
    public double porcentagemDesconto;
    public double valorFinalOrdem;
    public List<ItemServico> itemServicoLista;

    public Veiculo veiculo; //Atrubue um veiculo a ordem de serviço
    public Cliente cliente; //Atribue um cliente a ordem de serviço


    // Constutor
    public OrdemServico()
    {
        itemServicoLista = new List<ItemServico>();
        CalcularValorFinal(); // já calcula ao inicia
    }

    // para calcular o valor final
    public double CalcularValorFinal()
    {
        double soma = 0;

        foreach (var item in itemServicoLista)
        {
            soma += item.valorUnitario * item.quantidade;
        }

        // aplica desconto
        double desconto = soma * (porcentagemDesconto / 100);
        valorFinalOrdem = soma - desconto;

        //aplicando o desconto especial
        //cliente.DescontoEspecial(valorFinalOrdem);

        return valorFinalOrdem;

    }

    public void _OrdemServico()
    {
        var listaItens = new List<ItemServico>();
    }
}



