// See https://aka.ms/new-console-template for more information

Console.WriteLine("gum-graft generator by square3ang");
Console.WriteLine("NOTE: engine codes won't be included in the graft list, you need to add them manually if you need.");

Console.Write("Enter the folder path that dlls are located in: ");
var folder = Console.ReadLine()?.Trim()!;

if (string.IsNullOrEmpty(folder))
{
    Console.WriteLine("Folder path cannot be empty.");
    return;
}

if (!Directory.Exists(folder))
{
    Console.WriteLine("Folder does not exist.");
    return;
}
// load all dlls with dnlib
var dlls = Directory.GetFiles(folder, "*.dll");
if (dlls.Length == 0)
{
    Console.WriteLine("No dlls found in the folder.");
    return;
}
Console.WriteLine($"Found {dlls.Length} dlls in the folder.");
// load all dlls
var modules = new List<dnlib.DotNet.ModuleDefMD>();
foreach (var dll in dlls)
{
    var filename = Path.GetFileName(dll);
    //if (dll.EndsWith("__Generated.dll") || dll.EndsWith("mscorlib.dll")) continue;
    if (filename is "mscorlib.dll" or "__Generated.dll" || filename.StartsWith("System.") || filename.StartsWith("Unity.") || filename.StartsWith("Mono.") || filename.StartsWith("UnityEngine."))
    {
        Console.WriteLine($"Skipping {dll} as it is not a relevant assembly.");
        continue;
    }
    try
    {
        var module = dnlib.DotNet.ModuleDefMD.Load(dll);
        modules.Add(module);
        Console.WriteLine($"Loaded {dll}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Failed to load {dll}: {ex.Message}");
    }
}
// get all attributes from all modules
var attributes = new List<dnlib.DotNet.CustomAttribute>();
foreach (var module in modules)
{
    foreach (var type in module.Types)
    {
        foreach (var method in type.Methods)
        {
            if (method.HasCustomAttributes)
            {
                foreach (var attr in method.CustomAttributes)
                {
                    if (attr.TypeFullName == "Cpp2ILInjected.AddressAttribute")
                    {
                        attributes.Add(attr);
                    }
                }
            }
        }
    }
}

Console.WriteLine($"Found {attributes.Count} Cpp2ILInjected.AddressAttribute attributes in the dlls.");

var graftlist = "";
foreach (var attr in attributes)
{
    var off = (dnlib.DotNet.UTF8String)attr.GetField("Offset").Value;
    graftlist += "\n" + off.String;
}

graftlist = graftlist.Trim();

File.WriteAllText("graftlist.txt", graftlist);

Console.WriteLine("Generated!");