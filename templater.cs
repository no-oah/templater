// At the moment, the code for this tool is not very optimal.
// Maybe I will make it more optimal in the future, I don't know yet.

namespace templater;

using System.CommandLine;

class Program
{
    static Dictionary<string, string> langFile = new()
    {
        ["python"] = "py",
        ["csharp"] = "cs",
        ["javascript"] = "js",
        ["html"] = "html",
        ["css"] = "css"
    };


    static void Main(string[] args)
    {
        var root = new RootCommand("Creates templates");

        var createCommand = new Command("create", "Creates the files with code for specified template");
        var languageOptions = new Option<string>("--language") { Required = false };
        var templateOptions = new Option<string>("--template") { Required = false };

        createCommand.Options.Add(languageOptions);
        createCommand.Options.Add(templateOptions);

        createCommand.SetAction(result =>
        {
            Console.WriteLine($"Creating a (((language))) project with a (((template type))) template");
            createTemplate(result.GetValue(languageOptions), result.GetValue(templateOptions));
        });
        root.Subcommands.Add(createCommand);
        
        root.Parse(args).Invoke();
    }

    static void createTemplate(string language, string template, bool overwrite = false)
    {
        if (!langFile.TryGetValue(language, out var extension))
        {
            Console.WriteLine("Unknown language: " + language);
            return;
        }
        
        string sourceString = Path.Combine(AppContext.BaseDirectory, "templates", language, template);
        var sourceDir = new DirectoryInfo(sourceString);
        Console.WriteLine(sourceDir.FullName);

        if (!sourceDir.Exists)
        {
            Console.WriteLine("Template not found: " + template);
            return;
        }

        foreach (FileInfo file in sourceDir.GetFiles())
        {
            string destName = file.Name;
            file.CopyTo(destName, overwrite);
        }
        // maybe add some feedback here
        // Console.WriteLine($"Template created: ");
        return;
    }
}