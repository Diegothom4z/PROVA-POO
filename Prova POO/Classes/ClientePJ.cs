
public class ClientePJ : Cliente
{
    //pussue todos os atributos da classe Cliente

    //atributos adicionais especificos de Cliente PJ
    public string cnpj;
    public string nomeFantasia;
    public string razaoSocial;

    /*
    public override double DescontoEspecial(double valor)
    {
        if (valor > 500 && valor < 1000)
        {
            return valor * 0.06;

            if (valor > 1000)
            {
                return valor * 0.09;
            }
        }
        return 0;
    }
    */
}