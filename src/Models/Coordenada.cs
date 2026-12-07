namespace ColoniaEmMarte.Models;

// indica uma posição dentro do mapa 
public class Coordenada
{
    private const string Letras = "ABCDEFGH";       // posição da letra = coluna
    private const string Algarismos = "12345678";   // posição do algarismo = linha

    private int _linha;
    private int _coluna;

// cria uma cordenada 
    public Coordenada(int linha, int coluna)
    {
        _linha = linha;
        _coluna = coluna;
    }

    public int Linha
    {
        get { return _linha; }
    }

    public int Coluna
    {
        get { return _coluna; }
    }

    // converte um texto como "C2" numa Coordenada
    public static Coordenada? Ler(string texto)
    {
        if (texto.Length != 2)
        {
            return null;
        }

    // IndexOf devolve a posição do caracter
        int coluna = Letras.IndexOf(texto[0]);      // -1 se a letra não existir
        int linha = Algarismos.IndexOf(texto[1]);   // -1 se o algarismo não existir

        if (coluna == -1 || linha == -1)
        {
            return null;
        }

        return new Coordenada(linha, coluna);
    }

    
    public string ParaTexto()
    {
        return Letras.Substring(_coluna, 1) + Algarismos.Substring(_linha, 1);
    }
}