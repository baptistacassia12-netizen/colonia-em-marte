namespace ColoniaEmMarte;
public class Jogador
{
    // Nome único do jogador (distingue maiúsculas de minúsculas)
    public string Nome { get; }
    
    // Jogos terminados que o jogador venceu.
    public int Vitorias { get; private set; }

    // Jogos terminados que o jogador empatou.
    public int Empates { get; private set; }

    // Jogos terminados que o jogador perdeu (inclui desistências).
    public int Derrotas { get; private set; }

    //Total de jogos terminados em que o jogador participou.
    public int NumeroDeJogos => Vitorias + Empates + Derrotas;

    public Jogador(string nome)
    {
        Nome = nome;
    }

    public void RegistarVitoria() => Vitorias++;
    public void RegistarEmpate() => Empates++;
    public void RegistarDerrota() => Derrotas++;
}