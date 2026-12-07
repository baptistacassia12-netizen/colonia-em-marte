namespace ColoniaEmMarte.Controllers;


// Lê as instruções, escolhe o controller responsável e escreve a resposta.

public class ControladorPrincipal
{
    private ColoniaEmMarte.Models.SessaoDeJogo _sessao;
    private ColoniaEmMarte.Views.ConsolaView _view;
    private bool _modoEco;
    private JogadoresController _jogadores;
    private ConstrucaoController _construcao;
    private TesteController _teste;   // TEMPORÁRIO

    
    // Se for true, escreve cada instrução antes da resposta (só para testar).
  
    public ControladorPrincipal(bool modoEco)
    {
        _sessao = new ColoniaEmMarte.Models.SessaoDeJogo();
        _view = new ColoniaEmMarte.Views.ConsolaView();
        _modoEco = modoEco;
        _jogadores = new JogadoresController(_sessao);
        _construcao = new ConstrucaoController(_sessao);
        _teste = new TesteController(_sessao);
        
    }

    // Ciclo principal do programa
    public void Executar()
    {
        string? linha = _view.LerLinha();

        // Uma linha em branco (vazia ou só com espaços) ou o fim da entrada termina o programa.
        while (linha != null && linha.Trim() != "")
        {
            if (_modoEco)
            {
                _view.Escrever("> " + linha);
            }

            string[] args = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            _view.Escrever(ProcessarInstrucao(args));

            linha = _view.LerLinha();
        }
    }

    private string ProcessarInstrucao(string[] args)
    {
        switch (args[0])
        {
            case "RJ":
                return _jogadores.RegistarJogador(args);
            case "LJ":
                return _jogadores.ListarJogadores(args);
            case "IJ":
                return _jogadores.IniciarJogo(args);
            case "CM":
                return _construcao.ConstruirModulo(args);
            // DM, TR, DJ, TT, DS, TJ -> a cargo dos colegas

            // TEMPORÁRIO: instruções de teste (apagar antes da entrega).
            case "XV":
                return _teste.Ver(args);
            case "XP":
                return _teste.PassarVez(args);
            case "XD":
                return _teste.Desistir(args);
            case "XW":
                return _teste.DarVitoria(args);

            default:
                return ColoniaEmMarte.Views.Mensagens.InstrucaoInvalida;
        }
    }
}