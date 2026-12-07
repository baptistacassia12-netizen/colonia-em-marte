namespace ColoniaEmMarte.Models;


// Um jogo em curso: o mapa, os jogadores (pela ordem de jogo), a ronda,

public class Jogo
{
    private const int MaximoDeConstrucoesPorTurno = 2;
    private const int PeriodoDaTempestade = 4;   // rondas 4, 8, 12...

    // Pela ordem de jogo. Nunca perde ninguém: um desistente fica com Ativo = false.
    // Assim o número da Base não muda e o historial inclui os desistentes.
    private List<EstadoDoJogador> _estados;
    private Mapa _mapa;
    private int _indiceDaVez;          // posição em _estados do jogador da vez
    private int _ronda;
    private int _construcoesNoTurno;   // módulos que o jogador da vez já construiu

    // Cria o jogo: a posição na lista define a ordem de jogo e a Base 
    public Jogo(List<Jogador> participantes)
    {
        _estados = new List<EstadoDoJogador>();
        _mapa = new Mapa();

        for (int i = 0; i < participantes.Count; i++)
        {
            int numeroDaBase = i + 1;
            _estados.Add(new EstadoDoJogador(participantes[i], numeroDaBase));
            _mapa.ColocarBase(numeroDaBase);
        }

        _indiceDaVez = 0;
        _ronda = 1;
        _construcoesNoTurno = 0;
    }

    public Mapa MapaDeJogo
    {
        get { return _mapa; }
    }

    // Todos os estados pela ordem de jogo (inclui desistentes)
    public List<EstadoDoJogador> Estados
    {
        get { return _estados; }
    }

    public int Ronda
    {
        get { return _ronda; }
    }

    public bool EhRondaDeTempestade
    {
        get { return _ronda % PeriodoDaTempestade == 0; }
    }

    // Estado do jogador a quem pertence o turno atual
    public EstadoDoJogador EstadoDaVez
    {
        get { return _estados[_indiceDaVez]; }
    }

    // Número de jogadores que ainda não desistiram
    public int NumeroDeAtivos
    {
        get
        {
            int total = 0;
            for (int i = 0; i < _estados.Count; i++)
            {
                if (_estados[i].Ativo)
                {
                    total++;
                }
            }

            return total;
        }
    }

    // Devolve o estado do jogador ativo com este nome, ou null se o nome
   
    public EstadoDoJogador? ObterEstadoAtivo(string nome)
    {
        for (int i = 0; i < _estados.Count; i++)
        {
            if (_estados[i].Ativo && _estados[i].Jogador.Nome == nome)
            {
                return _estados[i];
            }
        }

        return null;
    }

    // Todos os jogadores que começaram o jogo, desistentes incluídos (para o historial)
    public List<Jogador> ListarParticipantes()
    {
        List<Jogador> participantes = new List<Jogador>();

        for (int i = 0; i < _estados.Count; i++)
        {
            participantes.Add(_estados[i].Jogador);
        }

        return participantes;
    }

    // Indica se o jogador da vez já construiu o máximo de módulos neste turno
    public bool LimiteDeConstrucoesAtingido()
    {
        return _construcoesNoTurno >= MaximoDeConstrucoesPorTurno;
    }

   
    // Constrói o  paga o bloco  custo, coloca-o no mapa e conta a construção.
   
    public void ConstruirModulo(EstadoDoJogador estado, char tipo, Coordenada coordenada)
    {
        estado.Gastar(Modulo.CustoEmMetal(tipo), Modulo.CustoEmEnergia(tipo));
        _mapa.ObterEspaco(coordenada).ColocarModulo(new Modulo(tipo, estado.NumeroDaBase));
        _construcoesNoTurno++;
    }

    
    // Passa a vez ao jogador ativo seguinte e põe o contador de construções a 0.
    
    public void PassarVez()
    {
        _construcoesNoTurno = 0;

        for (int i = _indiceDaVez + 1; i < _estados.Count; i++)
        {
            if (_estados[i].Ativo)
            {
                _indiceDaVez = i;
                return;
            }
        }

        // Chegámos ao fim da lista: começa uma nova ronda.
        _ronda++;

        for (int i = 0; i < _estados.Count; i++)
        {
            if (_estados[i].Ativo)
            {
                _indiceDaVez = i;
                return;
            }
        }
    }

   
    // Marca o jogador como desistente. Se era a vez dele, passa a vez (a mesma
    
    public void Desistir(EstadoDoJogador estado)
    {
        if (!estado.Ativo)
        {
            return;
        }

        bool eraAVezDele = (estado == EstadoDaVez);
        estado.MarcarComoDesistente();

        if (eraAVezDele)
        {
            PassarVez();
        }
    }
}