using System.Diagnostics;
using Lesson1;
bool isExit = true;
BlackList blackList = new BlackList();
while (isExit)
{
    int choice = Display.DisplayMenu();
    switch (choice)
    {
        case 1:
            GetAllProcesses();

            break;
        case 2:
            StartProcessByName();
            break;
        case 3:
            KillProcessById();
            break;
        case 4:
            KillProcessesByName();
            break;
        case 5:
            AddToBlackList();
            break;
        case 6:
            RemoveFromBlackList();
            break;
        case 7:
            isExit = false;
            break;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
}







void StartProcessByName()
{
    Console.Write("Enter name of process: ");
    string name = Console.ReadLine() ?? string.Empty;
    var check = blackList.checkProcess(name);
    var processes = ProcessNames();
    if (!check && processes.Contains(name))
    {
        Process.Start(name);
    }
    else if (!processes.Contains(name))
    {
        Console.WriteLine("This process does not exist!");
    }
    else
    {
        Console.WriteLine("This process is in the black list!");
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

List<string> ProcessNames()
{
    List<string> processNames = new List<string>();
    Process[] processes = Process.GetProcesses();
    foreach (Process process in processes)
    {
        processNames.Add(process.ProcessName);
    }
    return processNames;
}

void GetAllProcesses()
{
    Process[] processes = Process.GetProcesses();
    Console.WriteLine("List of all processes:");
    foreach (Process process in processes)
    {
        Console.WriteLine($"ID: {process.Id} | Name: {process.ProcessName} | Priority: {process.BasePriority.ToString()} | Threads count: {process.Threads.Count}");
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

void KillProcessById()
{
    Console.Write("Enter ID of process: ");
    int id;
    while (!int.TryParse(Console.ReadLine(), out id))
    {
        Console.Write("Invalid input. Please enter a valid process ID: ");
    }
    try
    {
        Process process = Process.GetProcessById(id);
        process.Kill();
        Console.WriteLine($"Process with ID {id} has been killed.");
    }
    catch (ArgumentException)
    {
        Console.WriteLine($"No process with ID {id} is running.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

void KillProcessesByName()
{
    Console.Write("Enter name of process: ");
    string name = Console.ReadLine() ?? string.Empty;
    var processes = Process.GetProcessesByName(name);
    if (processes is null)
    {
        Console.WriteLine($"No processes with the name {name} are running.");
        return;
    }
    foreach (Process process in processes)
    {
        try
        {
            process.Kill();
            Console.WriteLine($"Process {process.ProcessName} with ID {process.Id} has been killed.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while trying to kill process {process.ProcessName} with ID {process.Id}: {ex.Message}");
        }
    }
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

void AddToBlackList()
{
    Console.Write("Enter name of process to add to black list: ");
    string name = Console.ReadLine() ?? string.Empty;
    blackList.Add(name);
    Console.WriteLine($"Process {name} has been added to the black list.");
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}

void RemoveFromBlackList()
{
    Console.Write("Enter name of process to remove from black list: ");
    string name = Console.ReadLine() ?? string.Empty;
    blackList.Remove(name);
    Console.WriteLine($"Process {name} has been removed from the black list.");
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}


