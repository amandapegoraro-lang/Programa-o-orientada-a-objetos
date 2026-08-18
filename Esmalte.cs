
public class Esmalte
{
    private string _cor;
    private string _quantidade;
    private string _marca;

    public Esmalte(string cor, string quantidade, string marca)
    {
        _cor = cor;
        _quantidade = quantidade;
        _marca = marca;
    }
    public string getCor()
    {
        return _cor;
    }

    public void setCor(string cor)
    {
        _cor = cor;
    }

    public string getQuantidade()
    {
        return _quantidade;
    }

    public void setQuantidade(string quantidade)
    {
        _quantidade = quantidade;
    }

    public string getMarca()
    {
        return _marca;
    }

    public void setMarca(string marca)
    {
        _marca = marca;
    }

    public void Pintar()
    {
        Console.WriteLine("Pintando ...");
    }

    public void Decorar()
    {
        Console.WriteLine("Decorado!");
    }
}