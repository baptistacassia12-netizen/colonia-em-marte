namespace ColoniaEmMarte.Views;


public static class JogoView
{
    
    public static string FormatarRonda(ColoniaEmMarte.Models.Jogo jogo)
    {
        string nomeDaVez = jogo.EstadoDaVez.Jogador.Nome;

        if (jogo.EhRondaDeTempestade)
        {
            return "Ronda " + jogo.Ronda + " (tempestade) - Vez: " + nomeDaVez;
        }

        return "Ronda " + jogo.Ronda + " - Vez: " + nomeDaVez;
    }

  
    public static string FormatarDetalhes(ColoniaEmMarte.Models.Jogo jogo)
    {
        string saida = MapaView.Formatar(jogo.MapaDeJogo);
        saida = saida + Environment.NewLine + FormatarRonda(jogo);

        for (int i = 0; i < jogo.Estados.Count; i++)
        {
            ColoniaEmMarte.Models.EstadoDoJogador estado = jogo.Estados[i];

            if (estado.Ativo)
            {
                saida = saida + Environment.NewLine + "J" + estado.NumeroDaBase + " "
                        + estado.Jogador.Nome + " - E:" + estado.Energia + " A:" + estado.Agua
                        + " M:" + estado.Metal + " - Colonos: " + estado.Colonos;
            }
        }

        return saida;
    }
}