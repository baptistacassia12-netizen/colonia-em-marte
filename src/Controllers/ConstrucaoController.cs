namespace ColoniaEmMarte.Controllers;

// Instrução de construção: CM 
public class ConstrucaoController
{
    private ColoniaEmMarte.Models.SessaoDeJogo _sessao;

    public ConstrucaoController(ColoniaEmMarte.Models.SessaoDeJogo sessao)
    {
        _sessao = sessao;
    }


    public string ConstruirModulo(string[] args)
    {
       
        if (args.Length != 4)
        {
            return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }

        string nome = args[1];
        string tipoTexto = args[2];
        string coordenadaTexto = args[3];

        // Erro 1: não existe jogo em curso.
        ColoniaEmMarte.Models.Jogo? jogo = _sessao.JogoAtual;
        if (jogo == null)
        {
            return ColoniaEmMarte.Views.Mensagens.NaoExisteJogo;
        }

        // Erro 2: o nome não é de um jogador ativo no jogo.
        ColoniaEmMarte.Models.EstadoDoJogador? estado = jogo.ObterEstadoAtivo(nome);
        if (estado == null)
        {
            return ColoniaEmMarte.Views.Mensagens.JogadorNaoParticipa;
        }

        // Erro 3: não é a vez deste jogador.
        if (estado != jogo.EstadoDaVez)
        {
            return ColoniaEmMarte.Views.Mensagens.NaoEAVez;
        }

        // Erro 4: o tipo não é S, X nem H.
        if (!ColoniaEmMarte.Models.Modulo.TipoEhValido(tipoTexto))
        {
            return ColoniaEmMarte.Views.Mensagens.TipoInexistente;
        }

        char tipo = tipoTexto[0];

        // Erro 5: a coordenada não é válida.
        ColoniaEmMarte.Models.Coordenada? coordenada = ColoniaEmMarte.Models.Coordenada.Ler(coordenadaTexto);
        if (coordenada == null)
        {
            return ColoniaEmMarte.Views.Mensagens.CoordenadaInvalida;
        }

        // Erro 6: já construiu 2 módulos neste turno.
        if (jogo.LimiteDeConstrucoesAtingido())
        {
            return ColoniaEmMarte.Views.Mensagens.LimiteDeConstrucoes;
        }

        ColoniaEmMarte.Models.Mapa mapa = jogo.MapaDeJogo;
        ColoniaEmMarte.Models.Espaco espaco = mapa.ObterEspaco(coordenada);

        // Erro 7: o espaço tem uma Base atribuída ou um módulo.
        if (espaco.EstaOcupado())
        {
            return ColoniaEmMarte.Views.Mensagens.EspacoOcupado;
        }

        // Erro 8: o terreno não permite este módulo (inclui Cratera).
        if (!ColoniaEmMarte.Models.Modulo.TerrenoPermite(tipo, espaco.Terreno))
        {
            return ColoniaEmMarte.Views.Mensagens.TerrenoIncompativel;
        }

        // Erro 9: o espaço não é adjacente à Base nem a um módulo do jogador.
        if (!mapa.EstaLigadoAoJogador(coordenada, estado.NumeroDaBase))
        {
            return ColoniaEmMarte.Views.Mensagens.EspacoNaoLigado;
        }

        // Erro 10: o jogador não tem recursos para o custo.
        int custoEmMetal = ColoniaEmMarte.Models.Modulo.CustoEmMetal(tipo);
        int custoEmEnergia = ColoniaEmMarte.Models.Modulo.CustoEmEnergia(tipo);
        if (!estado.TemRecursos(custoEmMetal, custoEmEnergia))
        {
            return ColoniaEmMarte.Views.Mensagens.RecursosInsuficientes;
        }

        // Tudo certo: constrói.
        jogo.ConstruirModulo(estado, tipo, coordenada);
        return ColoniaEmMarte.Views.Mensagens.ModuloConstruido;
    }
}