public class Projetor
{
    private string _resolucao;
    private string _brilho;
    private int _tamanho;

    public Projetor(string resolucao, string brilho, int tamanho)
    {
        _resolucao = resolucao;
        _brilho = brilho;
        _tamanho = tamanho;

    }

    public string getResolucao()
    {
        return _resolucao;
    }

    public void setResolucao(string resolucao)
    {
        this._resolucao = resolucao;
    }

    public void projetor()
    {
        Console.WriteLine("projetando ...");
    }

    public void ajustarFoco()
    {
        Console.WriteLine("ajustando foco");
    }

    public string getBrilho()
    {
        return _brilho;
    }

    public void setBrilho(string brilho)
    {
        this._brilho = brilho;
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