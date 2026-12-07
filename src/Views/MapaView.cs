namespace ColoniaEmMarte.Views;


public static class MapaView
{
    
    public static string Formatar(ColoniaEmMarte.Models.Mapa mapa)
    {
        string saida = "";

        for (int linha = 0; linha < ColoniaEmMarte.Models.Mapa.Tamanho; linha++)
        {
            if (linha > 0)
            {
                saida = saida + Environment.NewLine;
            }

            saida = saida + (linha + 1);   // número da linha

            for (int coluna = 0; coluna < ColoniaEmMarte.Models.Mapa.Tamanho; coluna++)
            {
                saida = saida + " " + FormatarEspaco(mapa.ObterEspaco(linha, coluna));
            }
        }

        return saida;
    }

    
    private static string FormatarEspaco(ColoniaEmMarte.Models.Espaco espaco)
    {
        if (espaco.NumeroDaBase != 0)
        {
            return "B" + espaco.NumeroDaBase;
        }

        ColoniaEmMarte.Models.Modulo? modulo = espaco.ModuloConstruido;
        if (modulo != null)
        {
           
            return modulo.Tipo.ToString() + modulo.NumeroDoDono;
        }

        switch (espaco.Terreno)
        {
            case ColoniaEmMarte.Models.TipoDeTerreno.Gelo:
                return "~~";
            case ColoniaEmMarte.Models.TipoDeTerreno.Minerio:
                return "^^";
            case ColoniaEmMarte.Models.TipoDeTerreno.Cratera:
                return "##";
            default:
                return "--";
        }
    }
}