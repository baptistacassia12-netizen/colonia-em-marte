using System.Text;

namespace ColoniaEmMarte;


public static class ComandosDeJogadores
{
    private const string InstrucaoInvalida = "Instrução inválida.";

    public static string RegistarJogador(SessaoDeJogo sessao, string[] args)
    {
        if (args.Length != 2)
        {
            return InstrucaoInvalida;
        }

        return sessao.Registo.Registar(args[1])
            ? "Jogador registado com sucesso."
            : "Jogador existente.";
    }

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

        var saida = new StringBuilder();
        foreach (Jogador j in sessao.Registo.ListarOrdenados())
        {
            if (saida.Length > 0)
            {
                saida.AppendLine();
            }

            saida.Append($"{j.Nome} {j.NumeroDeJogos} {j.Vitorias} {j.Empates} {j.Derrotas}");
        }

        return saida.ToString();
    }

    public static string IniciarJogo(SessaoDeJogo sessao, string[] args)
    {
        int numeroDeNomes = args.Length - 1;
        if (numeroDeNomes < 2 || numeroDeNomes > 4)
        {
            return InstrucaoInvalida;
        }

        string[] nomes = args[1..];

        // Erros pela ordem do enunciado.
        if (sessao.JogoAtual != null)
        {
            return "Existe um jogo em curso.";
        }

        if (nomes.Any(nome => !sessao.Registo.Existe(nome)))
        {
            return "Jogador inexistente.";
        }

        if (nomes.Distinct(StringComparer.Ordinal).Count() != nomes.Length)
        {
            return "Jogador repetido.";
        }

        List<Jogador> participantes = nomes.Select(n => sessao.Registo.Obter(n)!).ToList();
        sessao.JogoAtual = new Jogo(participantes);
        return "Jogo iniciado com sucesso.";
    }
}