namespace ColoniaEmMarte.Models;


public class EstadoDoJogador
{
    private const int EnergiaInicial = 3;
    private const int AguaInicial = 2;
    private const int MetalInicial = 6;

    private Jogador _jogador;
    private int _numeroDaBase;
    private bool _ativo;
    private int _energia;
    private int _agua;
    private int _metal;
    private int _colonos;

    public EstadoDoJogador(Jogador jogador, int numeroDaBase)
    {
        _jogador = jogador;
        _numeroDaBase = numeroDaBase;
        _ativo = true;
        _energia = EnergiaInicial;
        _agua = AguaInicial;
        _metal = MetalInicial;
        _colonos = 0;
    }

    public Jogador Jogador
    {
        get { return _jogador; }
    }

    
    public int NumeroDaBase
    {
        get { return _numeroDaBase; }
    }

    
    public bool Ativo
    {
        get { return _ativo; }
    }

    public int Energia
    {
        get { return _energia; }
    }

    public int Agua
    {
        get { return _agua; }
    }

    public int Metal
    {
        get { return _metal; }
    }

    public int Colonos
    {
        get { return _colonos; }
    }

    
    public bool TemRecursos(int metal, int energia)
    {
        return _metal >= metal && _energia >= energia;
    }

   
    public void Gastar(int metal, int energia)
    {
        _metal = _metal - metal;
        _energia = _energia - energia;
    }

    public void MarcarComoDesistente()
    {
        _ativo = false;
    }
}