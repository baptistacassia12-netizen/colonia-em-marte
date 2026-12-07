namespace ColoniaEmMarte.Models;


// O mapa 8x8, guardado numa matriz de espaços. A matriz é indexada

public class Mapa
{
    public const int Tamanho = 8;

    private static readonly string[] DesenhoDoTerreno =
    {
        "PGPMMPGP",   // linha 1
        "MPPPCPPM",   // linha 2
        "PPGPPGPP",   // linha 3
        "CPMPGMPC",   // linha 4
        "CPMGPMPC",   // linha 5
        "PPGPPGPP",   // linha 6
        "MPPCPPPM",   // linha 7
        "PGPMMPGP"    // linha 8
    };

    // Posição de cada Base: a Base n está na linha LinhasDasBases[n - 1]
   
    private static readonly int[] LinhasDasBases = { 1, 6, 1, 6 };
    private static readonly int[] ColunasDasBases = { 1, 6, 6, 1 };

    // Os 4 vizinhos de um espaço: cima, baixo, esquerda, direita (nunca diagonais).
    private static readonly int[] DeslocamentoDaLinha = { -1, 1, 0, 0 };
    private static readonly int[] DeslocamentoDaColuna = { 0, 0, -1, 1 };

    private Espaco[,] _espacos = new Espaco[Tamanho, Tamanho];

    // Cria o mapa com os terrenos definidos e sem módulos nem Bases
    public Mapa()
    {
        for (int linha = 0; linha < Tamanho; linha++)
        {
            for (int coluna = 0; coluna < Tamanho; coluna++)
            {
                char letra = DesenhoDoTerreno[linha][coluna];
                _espacos[linha, coluna] = new Espaco(TerrenoDaLetra(letra));
            }
        }
    }

   
    public Espaco ObterEspaco(int linha, int coluna)
    {
        return _espacos[linha, coluna];
    }

    public Espaco ObterEspaco(Coordenada coordenada)
    {
        return _espacos[coordenada.Linha, coordenada.Coluna];
    }

    
    public void ColocarBase(int numeroDaBase)
    {
        int linha = LinhasDasBases[numeroDaBase - 1];
        int coluna = ColunasDasBases[numeroDaBase - 1];
        _espacos[linha, coluna].DefinirBase(numeroDaBase);
    }

    
    // Indica se o espaço é adjacente (cima, baixo, esquerda ou direita) 
   
    public bool EstaLigadoAoJogador(Coordenada alvo, int numeroDoJogador)
    {
        for (int i = 0; i < 4; i++)
        {
            int linha = alvo.Linha + DeslocamentoDaLinha[i];
            int coluna = alvo.Coluna + DeslocamentoDaColuna[i];

            if (EstaDentroDoMapa(linha, coluna))
            {
                Espaco vizinho = _espacos[linha, coluna];

                if (vizinho.NumeroDaBase == numeroDoJogador)
                {
                    return true;
                }

                Modulo? modulo = vizinho.ModuloConstruido;
                if (modulo != null && modulo.NumeroDoDono == numeroDoJogador)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool EstaDentroDoMapa(int linha, int coluna)
    {
        return linha >= 0 && linha < Tamanho && coluna >= 0 && coluna < Tamanho;
    }

    private TipoDeTerreno TerrenoDaLetra(char letra)
    {
        switch (letra)
        {
            case 'G':
                return TipoDeTerreno.Gelo;
            case 'M':
                return TipoDeTerreno.Minerio;
            case 'C':
                return TipoDeTerreno.Cratera;
            default:
                return TipoDeTerreno.Planicie;
        }
    }
}