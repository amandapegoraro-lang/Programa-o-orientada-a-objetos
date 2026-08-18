public class Cobra
{
    private string _especie;
    private int _tamanho;
    private int _peso;

    public Cobra(string especie, int tamanho, int peso)
    {
        _especie = especie;
        _tamanho = tamanho;
        _peso = peso;
    }
    public string getEspecie()
    {
        return _especie;
    }

    public void setEspecie(string especie)
    {
        _especie = especie;
    }

    public int getTamanho()
    {
        return _tamanho;
    }

    public void setTamanho(int tamanho)
    {
        _tamanho = tamanho;
    }

    public int getPeso()
    {
        return _peso;
    }

    public void setPeso(int peso)
    {
        _peso = peso;
    }

    public void Picar()
    {
        Console.WriteLine("Picou");
    }

    public void Cacar()
    {
        Console.WriteLine("Caçando");
    }
}
