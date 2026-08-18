public class Sensordepresenca
{
    private int _alcance;
    private string _sensibilidade;
    private string _tipo;

    public Sensordepresenca(int alcance, string sensibilidade, string tipo)
    {
        _alcance = alcance;
        _sensibilidade = sensibilidade;
        _tipo = tipo;

    }

    public int getAlcance()
    {
        return _alcance;
    }

    public void setAlcance(int alcance)
    {
        this._alcance = alcance;
    }

    public string getSensibilidade()
    {
        return _sensibilidade;
    }

    public void setSensibilidade(string sensibilidade)
    {
        this._sensibilidade = sensibilidade;
    }

    public string getTipo()
    {
        return _tipo;
    }

    public void setTipo(string tipo)
    {
        this._tipo = tipo;
    }

    public void detectarPresenca()
    {
        Console.WriteLine("Detectando ...");
    }

    public void ativarAlarme()
    {
        Console.WriteLine("alarme ativado");
    }
}

