public class Maquina
{
    private string _marca;
    private string _material;
    private int _preco;

    public Maquina(string marca, string material, int preco)
    {
        _marca = marca;
        _material = material;
        _preco = preco;

    }

    public string getMarca()
    {
        return _marca;
    }
    public string setMarca()
    {
        return _marca;
    }

    public void setMarca(string marca)
    {
        this._marca = marca;
    }

    public string getMaterial()
    {
        return _material;
    }
    public string setMaterial()
    {
        return _material;
    }
    public void setMaterial(string material)
    {
        this._material = material;
    }

    public int getPreco()
    {
        return _preco;
    }

    public int setPreco()
    {
        return _preco;
    }

    public void setPreco(int preco)
    {
        this._preco = preco;
    }


    public void imprimir()
    {
        Console.WriteLine("imprimindo ...");
    }

    public void aquecer()
    {
        Console.WriteLine("aquecendo");
    }
}