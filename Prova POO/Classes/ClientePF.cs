
public class ClientePF : Cliente
{
    //pussue todos os atributos da classe Cliente

    //atributos adicionais especificos de Cliente PF
    public string cpf;
    public string dataNascimento;
    public string nome;

    /*
    public override double DescontoEspecial(double valor)
    {
        if (valor > 500 && valor < 1000)
        {
            return valor * 0.05;

            if (valor > 1000)
            {
                return valor * 0.07;
            }
            
        }
        return 0;
    }
    */
}