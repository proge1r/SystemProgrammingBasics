using System;
using System.Diagnostics;
using System.IO;

string childExe = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ChildWorker.exe");

Console.WriteLine("--- System Process Management ---");

Console.WriteLine("\n[Tasks 1 & 2] Launching Child (Notepad for demo)...");
Process managerProc = Process.Start("notepad.exe");

Console.WriteLine("1. Wait for process to exit");
Console.WriteLine("2. Kill process immediately");
Console.Write("Your choice: ");
string choice = Console.ReadLine()?? "";

if (choice == "1")
{
    Console.WriteLine("Waiting for child process...");
    managerProc.WaitForExit();
    Console.WriteLine($"Child process finished with ExitCode: {managerProc.ExitCode}");
}
else
{
    managerProc.Kill();
    Console.WriteLine("Child process was terminated by parent.");
}

Console.WriteLine("\n[Task 3] Running Math Operation (7, 3, +)...");
ProcessStartInfo mathInfo = new ProcessStartInfo
{
    FileName = childExe,
    Arguments = "7 3 +",
    UseShellExecute = false
};

Process? mathProc = Process.Start(mathInfo);
mathProc?.WaitForExit();
Console.WriteLine($"Math Task finished with code: {mathProc?.ExitCode}");

Console.WriteLine("\n[Task 4] Running Word Search...");
string testFile = "sample.txt";
File.WriteAllText(testFile, "bicycle car bicycle motorcycle bicycle");

ProcessStartInfo searchInfo = new ProcessStartInfo
{
    FileName = childExe,
    Arguments = $"{testFile} bicycle",
    UseShellExecute = false
};

Process? searchProc = Process.Start(searchInfo);
searchProc?.WaitForExit();
Console.WriteLine($"Search Task finished with code: {searchProc?.ExitCode}");

Console.WriteLine("\nAll tasks completed. Press any key to close.");
Console.ReadKey();





