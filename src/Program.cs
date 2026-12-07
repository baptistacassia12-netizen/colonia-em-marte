// Com "dotnet run -- --eco" cada instrução é repetida antes da resposta (para testar).
// Sem essa opção, a saída é exatamente a do enunciado.
bool modoEco = args.Length > 0 && args[0] == "--eco";

ColoniaEmMarte.Controllers.ControladorPrincipal controlador =
    new ColoniaEmMarte.Controllers.ControladorPrincipal(modoEco);
controlador.Executar();