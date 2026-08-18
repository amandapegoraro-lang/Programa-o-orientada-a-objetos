public class Becker
{
    private int _capacidade;
    private string _material;
    private string _graduacao;

    public Becker(int capacidade, string material, string graduacao)
    {
        _capacidade = capacidade;
        _material = material;
        _graduacao = graduacao;
    }

    public int getCapacidade()
    {
        return _capacidade;
    }

    public int setCapacidade()
    {
        return _capacidade;
    }
    public void setCapacidade(int capacidade)
    {
        this._capacidade = capacidade;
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

    public string getGraduacao()
    {
        return _graduacao;
    }

    public string setGraduacao()
    {
        return _graduacao;
    }
    public void setGraduacao(string graduacao)
    {
        this._graduacao = graduacao;
    }
    public void armazenar()
    {
        Console.WriteLine("Armazenando");

    }

    public void misturar()
    {
        Console.WriteLine("Misturando");

    }

}