using System.Data;

Console.WriteLine("Hello");
var userInput = "";
var todoList = new List<string>()
{
    "Order a cake for the birthday party",
    "Buy train tickets for the weekend",
    "Take Lucky to the vet"
};

do
{
    Console.WriteLine();
    Console.WriteLine("""
    What do you want to do?
    [S]ee all TODOs
    [A]dd a TODO
    [R]emove a TODO
    [E]xit
    """);
    userInput = Console.ReadLine()!;
    userInput = userInput.ToUpper();

    switch (userInput)
    {
        case "S":
            SeeAllTODOs();
            break;

        case "A":
            AddTODO(todoDescription: "");
            break;
        case "R":
            RemoveTODO();
            break;
        case "E":
            Console.WriteLine("Press any key to close the application! Byebye :) ");
            break;
        default:
            Console.WriteLine("Incorrect input");
            break;
    }
} while (userInput != "E");

// Methods
//----------------------------------------
//See all TODOs
void SeeAllTODOs()
{
    ClearConsole();
    SelectionOption("See all TODOs");
    Console.WriteLine();
    IndexTODOs();

    if (todoList.Count == 0)
    {
        DontHasTODOs();
    }
    ClearConsole();
}
//Add TODOs
void AddTODO(string todoDescription)
{
    ClearConsole();
    SelectionOption("Add a TODO");
    Console.WriteLine("Enter the TODO description: ");
    todoDescription = Console.ReadLine()!;
    if (ThisTODOExists(todoDescription) == true)
    {
        Console.WriteLine("The description must be unnique.");
    }
    else if (todoDescription == "")
    {
        Console.WriteLine("The description cannot be empty.");
    }
    else
    {
        todoList.Add(todoDescription);
        Console.WriteLine("TODO successfully added: " + todoDescription);
    }
    ClearConsole();
}

// Remove TODOs
void RemoveTODO()
{
    ClearConsole();
    SelectionOption("Remove TODO");
    string userInputIndex;
    int index;
    bool convertedIndexInInt = false, todoRemoved = false;
    do
    {
        Console.WriteLine("Select the index of the TODO you want to remove: ");
        IndexTODOs();

        if (todoList.Count == 0)
        {
            Console.WriteLine("No TODOs have been added yet");
        }
        userInputIndex = Console.ReadLine()!;

        convertedIndexInInt = int.TryParse(userInputIndex, out index);
        if (convertedIndexInInt == false)
        {
            Console.WriteLine("Selected index cannot be empty");
        }
        else if (index < 1 || index > todoList.Count)
        {
            Console.WriteLine("The given index is not valid");
        }
        else
        {
            todoList.RemoveAt(index - 1);
            Console.WriteLine("TODO successfully removed");
            todoRemoved = true;
        }
        ClearConsole();
    } while (!todoRemoved);
}

void SelectionOption(string option)
{
    Console.WriteLine("Selected option: " + option);
}

void IndexTODOs()
{
    for (int index = 0; index < todoList.Count; index++)
    {
        Console.WriteLine($"{index + 1}. {todoList[index]}");
    }
}

void DontHasTODOs()
{
    Console.WriteLine("No TODOs have been added yet");
}

bool ThisTODOExists(string todoDescription) => todoList.Contains(todoDescription);

void ClearConsole()
{
    Console.ReadKey();
    Console.Clear();
}

Console.ReadKey();





