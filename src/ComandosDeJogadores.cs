namespace ColoniaEmMarte;

public static class ComandosDeJogadores
{
    private const string InstrucaoInvalida = "Instrução inválida.";

    // RJ NomeJogador
    public static string RegistarJogador(SessaoDeJogo sessao, string[] args)
    {
        if (args.Length != 2)
        {
            return InstrucaoInvalida;
        }

        if (sessao.Registo.Registar(args[1]))
        {
            return "Jogador registado com sucesso.";
        }

        return "Jogador existente.";
    }

    // LJ - uma lista por jogador: Nome Jogos Vitorias Empates Derrotas 
    public static string ListarJogadores(SessaoDeJogo sessao, string[] args)
    {
        if (args.Length != 1)
        {
            return InstrucaoInvalida;
        }

        if (sessao.Registo.Total == 0)
        {
            return "Sem jogadores registados.";
        }

        List<Jogador> jogadores = sessao.Registo.ListarOrdenados();
        string saida = "";

        for (int i = 0; i < jogadores.Count; i++)
        {
            Jogador j = jogadores[i];

            if (i > 0)
            {
                saida = saida + Environment.NewLine;
            }

            saida = saida + j.Nome + " " + j.NumeroDeJogos + " " + j.Vitorias
                    + " " + j.Empates + " " + j.Derrotas;
        }

        return saida;
    }

    // IJ 
    public static string IniciarJogo(SessaoDeJogo sessao, string[] args)
    {
        int numeroDeNomes = args.Length - 1;
        if (numeroDeNomes < 2 || numeroDeNomes > 4)
        {
            return InstrucaoInvalida;
        }

        // Erros pela ordem do enunciado.
        if (sessao.JogoAtual != null)
        {
            return "Existe um jogo em curso.";
        }

        for (int i = 1; i < args.Length; i++)
        {
            if (!sessao.Registo.Existe(args[i]))
            {
                return "Jogador inexistente.";
            }
        }

        for (int i = 1; i < args.Length; i++)
        {
            for (int j = i + 1; j < args.Length; j++)
            {
                if (args[i] == args[j])
                {
                    return "Jogador repetido.";
                }
            }
        }

        List<Jogador> participantes = new List<Jogador>();
        for (int i = 1; i < args.Length; i++)
        {
            Jogador? jogador = sessao.Registo.Obter(args[i]);
            if (jogador != null)
            {
                participantes.Add(jogador);
            }
        }

        sessao.JogoAtual = new Jogo(participantes);
        return "Jogo iniciado com sucesso.";
    }
}