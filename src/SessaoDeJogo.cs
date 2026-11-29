namespace ColoniaEmMarte;


public class SessaoDeJogo
{
    public RegistoDeJogadores Registo { get; } = new();

    public Jogo? JogoAtual { get; set; }
}