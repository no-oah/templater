// At the moment, the code for this tool is not very optimal.
// Maybe I will make it more optimal in the future, I don't know yet.

namespace templater;

using System.CommandLine;

class Program
{
    static List<string> languages = new()
    {
        "python",
        "csharp",
        "javascript",
        "html",
        "css"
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
            Console.WriteLine($"Creating a {result.GetValue(languageOptions)} project with a {result.GetValue(templateOptions)} template");
            createTemplate(result.GetValue(languageOptions), result.GetValue(templateOptions));
        });
        root.Subcommands.Add(createCommand);
        
        root.Parse(args).Invoke();
    }

    static void createTemplate(string language, string template, bool overwrite = false)
    {
        if (!languages.Contains(language))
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
        
        List<string> filesCreated = new List<string>();
        foreach (FileInfo file in sourceDir.GetFiles())
        {
            string destName = file.Name;
            file.CopyTo(destName, overwrite);
            filesCreated.Add(destName);
        }
        Console.WriteLine($"Templater succesfully created {filesCreated.Count} template files in {Directory.GetCurrentDirectory()},");
        foreach (string files in filesCreated) Console.WriteLine(files);
        return;
    }
}