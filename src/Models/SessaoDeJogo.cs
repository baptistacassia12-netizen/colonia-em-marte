namespace ColoniaEmMarte.Models;


//Estado global partilhado por todos os comandos: registo de jogadores 

public class SessaoDeJogo
{
    private RegistoDeJogadores _registo = new RegistoDeJogadores();
    private Jogo? _jogoAtual = null;

    public RegistoDeJogadores Registo
    {
        get { return _registo; }
    }

    //Jogo em curso. Pôr a null quando o jogo termina.</summary>
    public Jogo? JogoAtual
    {
        get { return _jogoAtual; }
        set { _jogoAtual = value; }
    }
}