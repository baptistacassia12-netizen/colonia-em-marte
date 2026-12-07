namespace ColoniaEmMarte.Models;


// Jogador registado no sistema. Guarda a identidade e o historial acumulado

public class Jogador
{
    private string _nome;
    private int _vitorias;
    private int _empates;
    private int _derrotas;

    public Jogador(string nome)
    {
        _nome = nome;
        _vitorias = 0;
        _empates = 0;
        _derrotas = 0;
    }

    // Nome único do jogador (distingue maiúsculas de minúsculas)
    public string Nome
    {
        get { return _nome; }
    }

    // Jogos terminados que o jogador venceu
    public int Vitorias
    {
        get { return _vitorias; }
    }

    // Jogos terminados que o jogador empatou
    public int Empates
    {
        get { return _empates; }
    }

    // Jogos terminados que o jogador perdeu (inclui desistências)
    public int Derrotas
    {
        get { return _derrotas; }
    }

    // Total de jogos terminados em que o jogador participou
    public int NumeroDeJogos
    {
        get { return _vitorias + _empates + _derrotas; }
    }

    public void RegistarVitoria()
    {
        _vitorias++;
    }

    public void RegistarEmpate()
    {
        _empates++;
    }

    public void RegistarDerrota()
    {
        _derrotas++;
    }
}