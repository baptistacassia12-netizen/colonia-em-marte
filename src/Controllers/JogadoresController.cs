namespace ColoniaEmMarte.Controllers;

/// Instruções RJ, LJ e IJ
public class JogadoresController
{
    private ColoniaEmMarte.Models.SessaoDeJogo _sessao;

    public JogadoresController(ColoniaEmMarte.Models.SessaoDeJogo sessao)
    {
        _sessao = sessao;
    }

    
    public string RegistarJogador(string[] args)
    {
        if (args.Length != 2)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        if (_sessao.Registo.Registar(args[1]))
        {
            return ColoniaEmMarte.Views.Mensagens.JogadorRegistado;
        }

        return ColoniaEmMarte.Views.Mensagens.JogadorExistente;
    }

   
    public string ListarJogadores(string[] args)
    {
        if (args.Length != 1)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        if (_sessao.Registo.Total == 0)
        {
            return ColoniaEmMarte.Views.Mensagens.SemJogadores;
        }

        return ColoniaEmMarte.Views.JogadoresView.FormatarListagem(_sessao.Registo.ListarOrdenados());
    }

   
    public string IniciarJogo(string[] args)
    {
        int numeroDeNomes = args.Length - 1;
        if (numeroDeNomes < 2 || numeroDeNomes > 4)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        // Erros pela ordem 
        if (_sessao.JogoAtual != null)
        {
            return ColoniaEmMarte.Views.Mensagens.JogoEmCurso;
        }

        for (int i = 1; i < args.Length; i++)
        {
            if (!_sessao.Registo.Existe(args[i]))
            {
                return ColoniaEmMarte.Views.Mensagens.JogadorInexistente;
            }
        }

        for (int i = 1; i < args.Length; i++)
        {
            for (int j = i + 1; j < args.Length; j++)
            {
                if (args[i] == args[j])
                {
                    return ColoniaEmMarte.Views.Mensagens.JogadorRepetido;
                }
            }
        }

        List<ColoniaEmMarte.Models.Jogador> participantes = new List<ColoniaEmMarte.Models.Jogador>();
        for (int i = 1; i < args.Length; i++)
        {
            ColoniaEmMarte.Models.Jogador? jogador = _sessao.Registo.Obter(args[i]);
            if (jogador != null)
            {
                participantes.Add(jogador);
            }
        }

        _sessao.JogoAtual = new ColoniaEmMarte.Models.Jogo(participantes);
        return ColoniaEmMarte.Views.Mensagens.JogoIniciado;
    }
}