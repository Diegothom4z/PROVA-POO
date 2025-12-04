
public class ItemServico
{
    public int id;
    public double valorUnitario;
    public int quantidade;

    public Servico servico; //atribue um servico ao item de serviço
    public OrdemServico OrdemServico; //atribue uma ordem de serviço ao Item de serviço

    public int itemServico(int quantidade)
    {
        if (quantidade > 0)
        {
            return quantidade;
        }
        else
        {
            throw new Exception("A quantidade deve ser maior que zero");
        }
    }
}