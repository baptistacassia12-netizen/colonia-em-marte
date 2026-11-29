namespace ColoniaEmMarte;

public class Jogo
{
    public IReadOnlyList<Jogador> Participantes { get; }

    public Jogo(IEnumerable<Jogador> participantes)
    {
        Participantes = participantes.ToList();
    }

    /// <summary>Número da Base (1 a 4) do jogador, segundo a ordem de jogo.</summary>
    public int NumeroDaBase(Jogador jogador)
    {
        for (int i = 0; i < Participantes.Count; i++)
        {
            if (Participantes[i] == jogador)
            {
                return i + 1;
            }
        }

        return -1;
    }
}