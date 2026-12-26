// TODO
// Examples
// Make GetTemplate use folder construction instead of the list
// Or make the list based off of current language folders
// Right now I'm using files as my get method for each template. That ignores potential folders that DO need to
// get copied. UPDATE THE GETTEMPLATE METHOD!!.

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
        "css",
        "cpp",
        "c",
        "rust"
    };

    static void Main(string[] args)
    {
        var root = new RootCommand("Creates templates");

        var createCommand = new Command("create", "Creates the files with code for specified template");
        var languageOptions = new Option<string>("--language") { Required = true };
        var templateOptions = new Option<string>("--template") { Required = true };

        createCommand.Options.Add(languageOptions);
        createCommand.Options.Add(templateOptions);

        createCommand.SetAction(result =>
        {
            Console.WriteLine($"Creating a {result.GetValue(languageOptions)} project with a {result.GetValue(templateOptions)} template");
            GetTemplate("COPY", result.GetValue(languageOptions), result.GetValue(templateOptions));
        });
        root.Subcommands.Add(createCommand);

        var readCommand = new Command("read", "Reads the .tmpnote file for specified template");
        readCommand.Options.Add(languageOptions);
        readCommand.Options.Add(templateOptions);
        
        readCommand.SetAction(result =>
        {
            Console.WriteLine($"NOTE FOR '{result.GetValue(languageOptions)}', '{result.GetValue(templateOptions)}'");
            GetTemplate("READ", result.GetValue(languageOptions), result.GetValue(templateOptions));
        });
        root.Subcommands.Add(readCommand);
        
        var listCommand = new Command("list", "Lists all templates");
        
        listCommand.SetAction(result =>
        {
            Console.WriteLine($"Listing all available templates");
            ListTemplates();
        });
        root.Subcommands.Add(listCommand);
        
        root.Parse(args).Invoke();
    }

    static void GetTemplate(string action, string language, string template, bool overwrite = false)
    {
        if (!languages.Contains(language))
        {
            Console.WriteLine("Unknown language: " + language);
            return;
        }
        
        string sourceString = Path.Combine(AppContext.BaseDirectory, "templates", language, template);
        var sourceDir = new DirectoryInfo(sourceString);

        if (!sourceDir.Exists)
        {
            Console.WriteLine("Template not found: " + template);
            return;
        }

        if (action == "COPY")
        {
            List<string> filesCreated = new List<string>();
            foreach (FileInfo file in sourceDir.GetFiles())
            {
                string destName = file.Name;
                if (file.Extension == ".tmpnote" || file.Extension == ".desc") continue;
                file.CopyTo(destName, overwrite);
                filesCreated.Add(destName);
            }
            Console.WriteLine($"Templater succesfully created {filesCreated.Count} template files in {Directory.GetCurrentDirectory()},");
            foreach (string files in filesCreated) Console.WriteLine(files);   
        }

        if (action == "READ")
        {
            string[] tmpnoteText;
            foreach (FileInfo file in sourceDir.GetFiles())
            {
                if (file.Extension == ".tmpnote")
                {
                    tmpnoteText = File.ReadAllLines(file.FullName);
                    foreach (string line in tmpnoteText) Console.WriteLine(line);
                }
            }
        }
        return;
    }

    static void ListTemplates()
    {
        var sourceDir = new DirectoryInfo(Path.Combine(AppContext.BaseDirectory, "templates")); // Make this function search subfolders too
        List<string> descPaths = new List<string>();
        foreach (FileInfo file in sourceDir.GetFiles())
        {
            if (file.Extension == ".desc")
            {
                descPaths.Add(file.FullName);
            }
        }

        foreach (string inputFile in descPaths)
        {
            string[] file = File.ReadAllLines(inputFile);
            foreach (string line in file)
            {
                Console.WriteLine(line);
            }
        }
    }
}