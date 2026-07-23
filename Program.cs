// C:\Windows\Microsoft.NET\assembly\GAC_MSIL\Microsoft.SqlServer.ManagedDTS\v4.0_16.0.0.0__89845dcd8080cc91\Microsoft.SqlServer.ManagedDTS.dll

using System;
using System.Linq;
using System.CommandLine;
using Microsoft.SqlServer.Dts.Runtime;

namespace DTSX_Win_Runner
{
    class Program
    {

        static int Main(string[] args)
        {
            var packageOption = new Option<string>("--package")
            {
                Description = "Path to the .dtsx package",
                Required = true
            };

            var configOption = new Option<string>("--config")
            {
                Description = "Path to the .dtsConfig file"
            };

            var rootCommand = new RootCommand("SSIS Package Runner");

            rootCommand.Options.Add(packageOption);
            rootCommand.Options.Add(configOption);

 
            rootCommand.SetAction(parseResult =>
            {
                string packagePath = parseResult.GetValue(packageOption);
                string configPath = parseResult.GetValue(configOption);

                RunPackage(packagePath, configPath);

                return 0; // exit code
            });

  
            return rootCommand.Parse(args).Invoke();
        }

        static void RunPackage(string packagePath, string configPath)
        {
            var app = new Application();
            var pkg = app.LoadPackage(packagePath, null);

            if (!string.IsNullOrEmpty(configPath))
            {
                foreach (Configuration cfg in pkg.Configurations)
                {
                    if (cfg.ConfigurationType == DTSConfigurationType.ConfigFile)
                    {
                        cfg.ConfigurationString = configPath;
                    }
                }
            }

            var result = pkg.Execute();
            Console.WriteLine($"Result: {result}");
        }

    }
}
