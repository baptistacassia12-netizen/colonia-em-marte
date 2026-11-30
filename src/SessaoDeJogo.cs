namespace ColoniaEmMarte;


public class SessaoDeJogo
{
   private RegistoDeJogadores _registo = new RegistoDeJogadores();
    private Jogo? _jogoAtual = null;

    public RegistoDeJogadores Registo
    {
        get { return _registo; }
    }

    // jogo em curso
    public Jogo? JogoAtual
    {
        get { return _jogoAtual; }
        set { _jogoAtual = value; }
    }
}