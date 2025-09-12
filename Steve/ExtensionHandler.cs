using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

namespace Steve;

public static class ExtensionHandler
{
    private static string extensionFilterFilePath =
        Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "ExtensionFilter");
    
    private static List<string> extensionFilters = new List<string>();

    public static void InitializeExtensionFilter()
    {
        try
        {
            if (!File.Exists(extensionFilterFilePath))
            {
                File.AppendAllLines(extensionFilterFilePath, [".exe", ".dll"]);
            }

            extensionFilters = File.ReadAllLines(extensionFilterFilePath).Select(entry => entry.ToLowerInvariant()).ToList();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }
    }
    
    public static bool CheckExtensionBlocked(string extension)
    {
        
        return extensionFilters.Contains(extension.ToLowerInvariant());
        
    }
}