public class Chapeu
{
    private string _cor;
    private string _material;
    private string _marca;

    public Chapeu(string cor, string material, string marca)
    {
        _cor = cor;
        _material = material;
        _marca = marca;

    }

    public string getCor()
    {
        return _cor;
    }

    public void setCor(string cor)
    {
        this._cor = cor;
    }

    public void vestir()
    {
        Console.WriteLine("Vestindo ...");
    }

    public void vender()
    {
        Console.WriteLine("Vendendo ...");
    }

    public string getMaterial()
    {
        return _material;
    }

    public void setMaterial(string material)
    {
        this._material = material;
    }

    public string getMarca()
    {
        return _marca;
    }

    public void setMarca(string marca)
    {
        this._marca = marca;
    }
}