namespace ColoniaEmMarte.Models;

public class Espaco
{
    private TipoDeTerreno _terreno;
    private Modulo? _moduloConstruido;
    private int _numeroDaBase;   // 0 = não há Base atribuída neste espaço

    public Espaco(TipoDeTerreno terreno)
    {
        _terreno = terreno;
        _moduloConstruido = null;
        _numeroDaBase = 0;
    }

    public TipoDeTerreno Terreno
    {
        get { return _terreno; }
    }

    
    public Modulo? ModuloConstruido
    {
        get { return _moduloConstruido; }
    }

        public int NumeroDaBase
    {
        get { return _numeroDaBase; }
    }

    
    public bool EstaOcupado()
    {
        return _numeroDaBase != 0 || _moduloConstruido != null;
    }

    public void DefinirBase(int numeroDaBase)
    {
        _numeroDaBase = numeroDaBase;
    }

    public void ColocarModulo(Modulo modulo)
    {
        _moduloConstruido = modulo;
    }
}