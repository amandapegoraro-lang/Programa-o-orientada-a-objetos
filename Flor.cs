public class Flor
{
    private string _cor;
    private string _especie;
    private int _tamanho;

    public Flor(string cor, string especie, int tamanho)
    {
        _cor = cor;
        _especie = especie;
        _tamanho = tamanho;

    }

    public string getCor()
    {
        return _cor;
    }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public void crescer()
    {
        Console.WriteLine("crescendo ...");
    }

    public void fotossintese()
    {
        Console.WriteLine("fazendo fotossintese");
    }

    public string getEspecie()
    {
        return _especie;
    }

    public void setEspecie(string especie)
    {
        this._especie = especie;
    }

    public int getTamanho()
    {
        return _tamanho;
    }

    public void setTamanho(int tamanho)
    {
        this._tamanho = tamanho;
    }

}
