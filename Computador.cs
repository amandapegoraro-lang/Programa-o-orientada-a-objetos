public class Computador
{
    private int _processador;
    private int _armazenamento;
    private string _marca;

    public Computador(int processador, int armazenamento, string marca)
    {
        _processador = processador;
        _armazenamento = armazenamento;
        _marca = marca;
    }

    public int getProcessador()
    {
        return _processador;
    }

    public int setProcessador()
    {
        return _processador;
    }
    public void setProcessador(int processador)
    {
        this._processador = processador;
    }

    public int getArmazenamento()
    {
        return _armazenamento;
    }

    public int setArmazenamento()
    {
        return _armazenamento;
    }
    public void setArmazenamento(int armazenamento)
    {
        this._armazenamento = armazenamento;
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

    public void pesquisar()
    {
        Console.WriteLine("Pesquisando");

    }

    public void estudar()
    {
        Console.WriteLine("Estudando");

    }

}