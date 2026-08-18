public class Termometro
{
    private int _tamanho;
    private string _tipo;
    private int _temperatura;

    public Termometro(int tamanho, string tipo, int temperatura)
    {
        _tamanho = tamanho;
        _tipo = tipo;
        _temperatura = temperatura;

    }

    public int getTamanho()
    {
        return _tamanho;
    }

    public void setTamanho(int tamanho)
    {
        this._tamanho = tamanho;
    }

    public string getTipo()
    {
        return _tipo;
    }

    public void setTipo(string tipo)
    {
        this._tipo = tipo;
    }

    public int getTemperatura()
    {
        return _temperatura;
    }

    public void setTemperatura(int temperatura)
    {
        this._temperatura = temperatura;
    }

    public void medir()
    {
        Console.WriteLine("Medindo ...");
    }

    public void exibir()
    {
        Console.WriteLine("temperatura atual");
    }

}