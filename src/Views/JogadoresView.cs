namespace ColoniaEmMarte.Views;


public static class JogadoresView
{
    
    public static string FormatarListagem(List<ColoniaEmMarte.Models.Jogador> jogadores)
    {
        string saida = "";

        for (int i = 0; i < jogadores.Count; i++)
        {
            ColoniaEmMarte.Models.Jogador j = jogadores[i];

            if (i > 0)
            {
                saida = saida + Environment.NewLine;
            }

            saida = saida + j.Nome + " " + j.NumeroDeJogos + " " + j.Vitorias
                    + " " + j.Empates + " " + j.Derrotas;
        }

        return saida;
    }
}