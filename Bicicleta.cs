public class Bicicleta
{
    private int _preco;
    private string _modelo;
    private string _TipoFreio;

    public Bicicleta(int preco, string modelo, string TipoFreio)
    {
        _preco = preco;
        _modelo = modelo;
        _TipoFreio = TipoFreio;
    }
    public int getPreco()
    {
        return _preco;
    }

    public void setPreco(int preco)
    {
        _preco = preco;
    }

    public string getModelo()
    {
        return _modelo;
    }

    public void setModelo(string modelo)
    {
        _modelo = modelo;
    }

    public string getTipoFreio()
    {
        return _TipoFreio;
    }

    public void setTipoFreio(string TipoFreio)
    {
        _TipoFreio = TipoFreio;
    }

    public void Pedalar()
    {
        Console.WriteLine("Pedalando ...");
    }

    public void Freiar()
    {
        Console.WriteLine("Freiando!");
    }
}