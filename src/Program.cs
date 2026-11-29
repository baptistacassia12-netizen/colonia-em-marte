using ColoniaEmMarte;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var sessao = new SessaoDeJogo();

string? linha = Console.ReadLine();

// Termina com linha em branco (vazia ou só com espaços).
// O teste a null cobre o fim do ficheiro quando se usa input redirecionado.
while (linha != null && linha.Trim() != "")
{
    string[] args = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string saida;

    switch (args[0])
    {
        case "RJ":
            saida = ComandosDeJogadores.RegistarJogador(sessao, args);
            break;
        case "LJ":
            saida = ComandosDeJogadores.ListarJogadores(sessao, args);
            break;
        case "IJ":
            saida = ComandosDeJogadores.IniciarJogo(sessao, args);
            break;
        // CM, DM, TR, DJ, TT, DS, TJ -> a cargo dos colegas
        default:
            saida = "Instrução inválida.";
            break;
    }

    Console.WriteLine(saida);
    linha = Console.ReadLine();
}