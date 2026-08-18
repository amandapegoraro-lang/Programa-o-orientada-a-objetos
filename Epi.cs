public class Epi
{
    private int _tamanho;
    private string _tipo;
    private string _material;

    public Epi(int tamanho, string tipo, string material)
    {
        _tamanho = tamanho;
        _tipo = tipo;
        _material = material;
    }

    public int getTamanho()
    {
        return _tamanho;
    }

    public int setTamanho()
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

    public string setTipo()
    {
        return _tipo;
    }
    public void setTipo(string tipo)
    {
        this._tipo = tipo;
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

    public void proteger()
    {
        Console.WriteLine("Protegendo");

    }

    public void ajustar()
    {
        Console.WriteLine("Ajustando");

    }

}
