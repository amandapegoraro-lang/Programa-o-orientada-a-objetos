public class Camera
{
    private int _resolucao;
    private int _alcance;
    private int _armazenamento;

    public Camera(int resolucao, int alcance, int armazenamento)
    {
        _resolucao = resolucao;
        _alcance = alcance;
        _armazenamento = armazenamento;

    }

    public int getResoluçao()
    {
        return _resolucao;
    }
    public void setResolucao(int resolucao)
    {
        this._resolucao = resolucao;
    }

    public void gravar()
    {
        Console.WriteLine("gravando ...");
    }

    public void detectar()
    {
        Console.WriteLine("detectando movimento");
    }

    public int getAlcance()
    {
        return _alcance;
    }
    public int setAlcance()
    {
        return _alcance;
    }

    public int getArmazenamento()
    {
        return _armazenamento;
    }

    public void setArmazenamento(int armazenamento)
    {
        this._armazenamento = armazenamento;
    }
}
