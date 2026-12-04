using System.ComponentModel.Design.Serialization;
using System.Xml.Linq;
string xmlpath = Path.Combine(AppContext.BaseDirectory, "Inställningar.xml");

if (!File.Exists(xmlpath))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Filen Inställningar.xml hittades inte");
    Console.ResetColor();
    return 1;
}

//Läs in filen 
XElement root = XDocument.Load(xmlpath).Root!;

// Kontrollerar settings
if (root.Name != "Settings")
{
    
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Settings hittades inte i Inställningar.xml");
    Console.ResetColor();
    return 1;

}

//Hämtar input från filen
string logpath = root.Element("Log")?.Value.Trim() ?? "";
logpath = logpath.Replace('\\', Path.DirectorySeparatorChar);

if (logpath == "")
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Log hittades inte i Inställningar.xml");
    Console.ResetColor();
    return 1; 
}

// Kontrollera att loggmappen finns
string? logfolder = Path.GetDirectoryName(Path.GetFullPath(logpath));
if (string.IsNullOrEmpty(logfolder) || !Directory.Exists(logfolder))
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Loggmappen hittades inte: " + logfolder);
    Console.ResetColor();
    return 1;
}

//Directory element 
var directories = root.Elements("Directory");

if (!directories.Any())
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Directory hittades inte i Inställningar.xml ");
    Console.ResetColor();
    return 1;
}

//Gå igenom Directory element
foreach(var directory in directories)
{
    string name = directory.Element("Name")?.Value.Trim() ?? "";
    string input = directory.Element("Input")?.Value.Trim() ?? "";
    string output = directory.Element("Output")?.Value.Trim() ?? "";
    var types = directory.Elements("Type");


// Kontrollera att alla värden finns
    if (name == "" || input == "" || output == "" || !types.Any())
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Ett Directory-element saknar värden");
        Console.ResetColor();
        return 1;
    }

// Kontrollera att Input-mappen finns
    if (!Directory.Exists(input))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Mappen hittades inte: " + input);
        Console.ResetColor();
        return 1;
    }


 //Kontrollerar om output-mappen finns
    if (!Directory.Exists(output))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Mappen hittades inte: " + output);
        Console.ResetColor();
        return 1;

    }

    // Kontrollerar om filändelserna är rätt
    foreach (var type in types)
    {
        if(type.Value.Trim() == "")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Filändelse saknas");
            Console.ResetColor();
            return 1;

        }
    }

}

List<FileSystemWatcher> watchers = new();

foreach (var directory in directories)
{
    string input = directory.Element("Input")?.Value.Trim() ?? "";
    string name = directory.Element("Name")?.Value.Trim() ?? "";
    string output = directory.Element("Output")?.Value.Trim() ?? "";
    var types = directory.Elements("Type");
    

    FileSystemWatcher watcher = new FileSystemWatcher(input);

    watcher.Created += (sender, e) =>
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Händelse: " + e.FullPath);
    Console.ResetColor();

    string filetype = Path.GetExtension(e.FullPath);
    string filename = Path.GetFileName(e.FullPath);

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Ändelse: '" + filetype + "'");  
    Console.ResetColor();

foreach (var type in types)
        {
            if (string.Equals(type.Value.Trim(), filetype, StringComparison.OrdinalIgnoreCase))
            {
                string target = Path.Combine(output, filename);

                if (FileIsReady(e.FullPath))
                {
                    File.Move(e.FullPath, target, overwrite: true);

                    File.AppendAllText(
                        logpath,
                        filename + " flyttades till " + name + Environment.NewLine);

                    return;
                }
            }
        };

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Ny fil upptäckt: " + e.Name);
        Console.ResetColor();
    };

    watchers.Add(watcher);

    Console.WriteLine("Bevakar: " + input);

    watcher.EnableRaisingEvents = true;
}

// Håll programmet igång
Task.Delay(Timeout.Infinite).Wait();

return 0;

// Kontrollerar om filen är tillgänglig
static bool FileIsReady(string path)
{
    for (int i = 0; i < 20; i++)
    {
        try
        {
            using FileStream stream = File.Open(
                path,
                FileMode.Open,
                FileAccess.ReadWrite,
                FileShare.None);

            return true;
        }
        catch (IOException)
        {
            Thread.Sleep(100);
        }
    }

    return false;
}


    