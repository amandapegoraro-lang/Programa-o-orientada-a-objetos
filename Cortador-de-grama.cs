public class Cortador
{
    private int _potencia;
    private int _tamanho;
    private string _combustivel;

    public Cortador(int potencia, int tamanho, string combustivel)
    {
        _potencia = potencia;
        _tamanho = tamanho;
        _combustivel = combustivel;

    }

    public int getPotencia()
    {
        return _potencia;
    }

    public void setPotencia(int potencia)
    {
        this._potencia = potencia;
    }

    public void cortar()
    {
        Console.WriteLine("cortando ...");
    }

    public void ligar()
    {
        Console.WriteLine("cortador ligado");
    }

    public int getTamanho()
    {
        return _tamanho;
    }

    public void setTamanho(int tamanho)
    {
        this._tamanho = tamanho;
    }

    public string getCombustivel()
    {
        return _combustivel;
    }

    public void setCombustivel(string combustivel)
    {
        this._combustivel = combustivel;
    }

}
