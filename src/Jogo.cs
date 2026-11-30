namespace ColoniaEmMarte;

public class Jogo
{

    private static readonly int[] ColunasDasBases = { 1, 6, 6, 1 };
    private static readonly int[] LinhasDasBases = { 1, 6, 1, 6 };
    private const string LetrasDasColunas = "ABCDEFGH";

    private List<Jogador> _participantes; // pela ordem de jogo
    private bool[] _ativos;               
    private int _indiceDaVez;            
    private int _ronda;

    public Jogo(List<Jogador> participantes)
    {
        _participantes = new List<Jogador>(participantes);
        _ativos = new bool[_participantes.Count];

        for (int i = 0; i < _ativos.Length; i++)
        {
            _ativos[i] = true;
        }

        _indiceDaVez = 0; // começa o primeiro jogador
        _ronda = 1;
    }

    // ter todos os participantes pela ordem de jogo 
    public List<Jogador> Participantes
    {
        get { return _participantes; }
    }

    // Ronda atual (começa em 1)
    public int Ronda
    {
        get { return _ronda; }
    }

    // As rondas múltiplas de 4 são rondas de tempestade 
    public bool EhRondaDeTempestade
    {
        get { return _ronda % 4 == 0; }
    }

    /// jogador a quem pertence o turno atual
    public Jogador JogadorDaVez
    {
        get { return _participantes[_indiceDaVez]; }
    }

    //numero de jogadores que ainda não desistiram 
    public int NumeroDeAtivos
    {
        get
        {
            int total = 0;
            for (int i = 0; i < _ativos.Length; i++)
            {
                if (_ativos[i])
                {
                    total++;
                }
            }

            return total;
        }
    }

    // a posição do jogador na ordem de jogo ou -1 se não participa 
    private int IndiceDe(Jogador jogador)
    {
        for (int i = 0; i < _participantes.Count; i++)
        {
            if (_participantes[i] == jogador)
            {
                return i;
            }
        }

        return -1;
    }


    public int NumeroDaBase(Jogador jogador)
    {
        int indice = IndiceDe(jogador);

        if (indice == -1)
        {
            return -1;
        }

        return indice + 1;
    }

    public int ColunaDaBase(int numeroDaBase)
    {
        return ColunasDasBases[numeroDaBase - 1];
    }

    public int LinhaDaBase(int numeroDaBase)
    {
        return LinhasDasBases[numeroDaBase - 1];
    }

    public string CoordenadaDaBase(int numeroDaBase)
    {
        int coluna = ColunaDaBase(numeroDaBase);
        int linha = LinhaDaBase(numeroDaBase);

        return LetrasDasColunas.Substring(coluna, 1) + (linha + 1);
    }

    public bool EstaAtivo(Jogador jogador)
    {
        int indice = IndiceDe(jogador);

        return indice != -1 && _ativos[indice];
    }
   
    public void PassarVez()
    {
        for (int i = _indiceDaVez + 1; i < _participantes.Count; i++)
        {
            if (_ativos[i])
            {
                _indiceDaVez = i;
                return;
            }
        }

        _ronda++;

        for (int i = 0; i < _participantes.Count; i++)
        {
            if (_ativos[i])
            {
                _indiceDaVez = i;
                return;
            }
        }
    }


    public void Desistir(Jogador jogador)
    {
        int indice = IndiceDe(jogador);

        if (indice == -1 || !_ativos[indice])
        {
            return;
        }

        _ativos[indice] = false;

        if (indice == _indiceDaVez)
        {
            PassarVez();
        }
    }
}