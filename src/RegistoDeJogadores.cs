  namespace ColoniaEmMarte;

public class RegistoDeJogadores
{
    private readonly Dictionary<string, Jogador> _jogadores = new(StringComparer.Ordinal);

    public int Total => _jogadores.Count;

    public bool Existe(string nome) => _jogadores.ContainsKey(nome);

  
    public Jogador? Obter(string nome) =>
        _jogadores.TryGetValue(nome, out Jogador? jogador) ? jogador : null;


    public bool Registar(string nome)
    {
        if (Existe(nome))
        {
            return false;
        }

        _jogadores.Add(nome, new Jogador(nome));
        return true;
    }


    public List<Jogador> ListarOrdenados()
    {
        List<Jogador> lista = _jogadores.Values.ToList();
        lista.Sort(CompararParaListagem);
        return lista;
    }


    public void RegistarResultado(
        IEnumerable<Jogador> participantes,
        IReadOnlyCollection<Jogador> melhores,
        bool houveEmpate)
    {
        foreach (Jogador participante in participantes)
        {
            if (!melhores.Contains(participante))
            {
                participante.RegistarDerrota();
            }
            else if (houveEmpate)
            {
                participante.RegistarEmpate();
            }
            else
            {
                participante.RegistarVitoria();
            }
        }
    }

    private static int CompararParaListagem(Jogador a, Jogador b)
    {
        int porVitorias = b.Vitorias.CompareTo(a.Vitorias);
        return porVitorias != 0 ? porVitorias : string.CompareOrdinal(a.Nome, b.Nome);
    }
}