namespace ColoniaEmMarte.Controllers;

// ISSO É SÓ PARA TESTAR 
/// Instruções X... só para testar APAGAR antes da entrega

public class TesteController
{
    private ColoniaEmMarte.Models.SessaoDeJogo _sessao;

    public TesteController(ColoniaEmMarte.Models.SessaoDeJogo sessao)
    {
        _sessao = sessao;
    }

   
    public string Ver(string[] args)
    {
        if (args.Length != 1)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        ColoniaEmMarte.Models.Jogo? jogo = _sessao.JogoAtual;
        if (jogo == null)
        {
            return ColoniaEmMarte.Views.Mensagens.NaoExisteJogo;
        }

        return ColoniaEmMarte.Views.JogoView.FormatarDetalhes(jogo);
    }

  
    public string PassarVez(string[] args)
    {
        if (args.Length != 1)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        ColoniaEmMarte.Models.Jogo? jogo = _sessao.JogoAtual;
        if (jogo == null)
        {
            return ColoniaEmMarte.Views.Mensagens.NaoExisteJogo;
        }

        jogo.PassarVez();
        return ColoniaEmMarte.Views.JogoView.FormatarRonda(jogo);
    }

   
    public string Desistir(string[] args)
    {
        if (args.Length != 2)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        ColoniaEmMarte.Models.Jogo? jogo = _sessao.JogoAtual;
        if (jogo == null)
        {
            return ColoniaEmMarte.Views.Mensagens.NaoExisteJogo;
        }

        ColoniaEmMarte.Models.EstadoDoJogador? estado = jogo.ObterEstadoAtivo(args[1]);
        if (estado == null)
        {
            return ColoniaEmMarte.Views.Mensagens.JogadorNaoParticipa;
        }

        jogo.Desistir(estado);
        return ColoniaEmMarte.Views.JogoView.FormatarRonda(jogo);
    }

    
    public string DarVitoria(string[] args)
    {
        if (args.Length != 2)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        ColoniaEmMarte.Models.Jogador? jogador = _sessao.Registo.Obter(args[1]);
        if (jogador == null)
        {
            return ColoniaEmMarte.Views.Mensagens.JogadorInexistente;
        }

        jogador.RegistarVitoria();
        return "Vitória somada.";
    }
}