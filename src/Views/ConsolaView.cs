namespace ColoniaEmMarte.Views;


public class ConsolaView
{
    public ConsolaView()
    {
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
    }

    
    public string? LerLinha()
    {
        return Console.ReadLine();
    }

    
    public void Escrever(string texto)
    {
        Console.WriteLine(texto);
    }
}