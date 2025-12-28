Console.WriteLine("Bem vindo!");
var userInput = "";
var listaTodo = new List<string>()
{
    "Pedir um bolo para a festa de aniversário",
    "Comprar passagens de trem para o final de semana",
    "Levar Lucky ao veterinário"
};
do {
    Console.WriteLine();
    Console.WriteLine("""
    O que você quer fazer?
    [V]er todos os TODOs
    [A]dicionar um TODO
    [R]emover um TODO
    [S]air
    """);
    userInput = Console.ReadLine()!;
    userInput = userInput.ToUpper();
    switch (userInput)
    {
        case "V":
            VerTodosTODOs();
            break;
        case "A":
            AdicionarTODO(descricaoTODO: "");
            break;
        case "R":
            RemoverTODO();
            break;
        case "S":
            Console.WriteLine("Pressione qualquer tecla para fechar a aplicação! Tchau :) ");
            break;
        default:
            Console.WriteLine("Entrada incorreta");
            break;
    }
} while (userInput != "S");

// Métodos
//----------------------------------------
//Ver todos os TODOs
void VerTodosTODOs()
{
    LimparConsole();
    OpcaoSelecionada("Ver todos os TODOs");
    Console.WriteLine();
    IndexarTODOs();
    if (listaTodo.Count == 0)
    {
        NaoTemTODOs();
    }
    LimparConsole();
}
//Adicionar um TODO
void AdicionarTODO(string descricaoTODO)
{
    LimparConsole();
    OpcaoSelecionada("Adicionar um TODO");
    Console.WriteLine();
    Console.WriteLine("Digite a descrição do TODO que você quer adicionar:");
    descricaoTODO = Console.ReadLine()!;
    listaTodo.Add(descricaoTODO);
    Console.WriteLine($"O TODO '{descricaoTODO}' foi adicionado com sucesso!");
    LimparConsole();
}
//Remover um TODO
void RemoverTODO()
{
    LimparConsole();
    OpcaoSelecionada("Remover um TODO");
    Console.WriteLine();
    IndexarTODOs();
    if (listaTodo.Count == 0)
    {
        NaoTemTODOs();
    }
    else
    {
        Console.WriteLine("Digite o número do TODO que você quer remover:");
        var inputNumeroTODO = Console.ReadLine()!;
        if (int.TryParse(inputNumeroTODO, out int numeroTODO))
        {
            if (numeroTODO >= 1 && numeroTODO <= listaTodo.Count)
            {
                var todoRemovido = listaTodo[numeroTODO - 1];
                listaTodo.RemoveAt(numeroTODO - 1);
                Console.WriteLine($"O TODO '{todoRemovido}' foi removido com sucesso!");
            }
            else
            {
                Console.WriteLine("Número inválido. Nenhum TODO foi removido.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida. Nenhum TODO foi removido.");
        }
    }
    LimparConsole();
}
//Funções auxiliares
//----------------------------------------
void LimparConsole()
{
    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla para continuar...");
    Console.ReadKey();
    Console.Clear();
}
void OpcaoSelecionada(string opcao)
{
    Console.WriteLine($"Opção selecionada: {opcao}");
}
void IndexarTODOs()
{
    for (int i = 0; i < listaTodo.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {listaTodo[i]}");
    }
}
void NaoTemTODOs()
{
    Console.WriteLine("Nenhum TODO foi adicionado ainda.");
}


