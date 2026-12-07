namespace ColoniaEmMarte.Models;

//um módulo ja contruído no mapa
// tem as regras de cada tipo o custo e o terreno que pode ser contruido
public class Modulo
{
    // os 3 tipos de modulos 
    public const char PainelSolar = 'S';
    public const char Extrator = 'X';
    public const char Habitat = 'H';

    private char _tipo;
    private int _numeroDoDono; // o numero do jogador 

    public Modulo(char tipo, int numeroDoDono)
    {
        _tipo = tipo;
        _numeroDoDono = numeroDoDono;
    }

    
    public char Tipo
    {
        get { return _tipo; }
    }

    
    public int NumeroDoDono
    {
        get { return _numeroDoDono; }
    }

    // devolve true se for s,x,ou h e false de for outra coisa 
    public static bool TipoEhValido(string texto)
    {
        return texto == "S" || texto == "X" || texto == "H";
    }

    // faz o calculo do custo do metal, e devolve 3 para habitat e 2 para as outras coisas 
    public static int CustoEmMetal(char tipo)
    {
        if (tipo == Habitat)
        {
            return 3;
        }

        return 2;
    }

    // faz o calculo do custo da energia
    public static int CustoEmEnergia(char tipo)
    {
        if (tipo == PainelSolar)
        {
            return 0;
        }

        return 1;
    }

// painel solar e habital só em planicies 
    public static bool TerrenoPermite(char tipo, TipoDeTerreno terreno)
    {
        if (tipo == PainelSolar || tipo == Habitat)
        {
            return terreno == TipoDeTerreno.Planicie;
        }

        // Só pode ser Extrator.
        return terreno == TipoDeTerreno.Gelo || terreno == TipoDeTerreno.Minerio;
    }
}