namespace ColoniaEmMarte.Models;


// Todos os jogadores registados e respetivo historial.

public class RegistoDeJogadores
{
    private List<Jogador> _jogadores = new List<Jogador>();

    // Número de jogadores registados
    public int Total
    {
        get { return _jogadores.Count; }
    }

    // Devolve o jogador com este nome, ou null se não existir
    public Jogador? Obter(string nome)
    {
        for (int i = 0; i < _jogadores.Count; i++)
        {
            if (_jogadores[i].Nome == nome)
            {
                return _jogadores[i];
            }
        }

        return null;
    }

    // Indica se já existe um jogador com este nome
    public bool Existe(string nome)
    {
        return Obter(nome) != null;
    }

    // Regista um jogador. Devolve false se o nome já existia
    public bool Registar(string nome)
    {
        if (Existe(nome))
        {
            return false;
        }

        _jogadores.Add(new Jogador(nome));
        return true;
    }

   
    // Devolve uma cópia da lista ordenada por vitórias (decrescente) e, em
   
    public List<Jogador> ListarOrdenados()
    {
        List<Jogador> lista = new List<Jogador>(_jogadores);

        for (int i = 0; i < lista.Count - 1; i++)
        {
            for (int j = 0; j < lista.Count - 1 - i; j++)
            {
                if (DeveVirAntes(lista[j + 1], lista[j]))
                {
                    Jogador auxiliar = lista[j];
                    lista[j] = lista[j + 1];
                    lista[j + 1] = auxiliar;
                }
            }
        }

        return lista;
    }

  
    // Atualiza o historial de todos os participantes de um jogo terminado
  
    public void RegistarResultado(List<Jogador> participantes, List<Jogador> melhores, bool houveEmpate)
    {
        for (int i = 0; i < participantes.Count; i++)
        {
            Jogador participante = participantes[i];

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

    // Indica se o jogador a deve aparecer antes do jogador b na listagem
    private bool DeveVirAntes(Jogador a, Jogador b)
    {
        if (a.Vitorias != b.Vitorias)
        {
            return a.Vitorias > b.Vitorias;
        }

        return string.CompareOrdinal(a.Nome, b.Nome) < 0;
    }
}