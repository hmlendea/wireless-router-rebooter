using System;
using System.IO;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using NuciCLI.Arguments;
using NuciLog;
using NuciLog.Configuration;
using NuciLog.Core;
using NuciWeb.Automation;
using NuciWeb.Automation.Selenium;
using OpenQA.Selenium;

using WirelessRouterRebooter.Configuration;
using WirelessRouterRebooter.Logging;
using WirelessRouterRebooter.Service;
using WirelessRouterRebooter.Service.Models;
using WirelessRouterRebooter.Service.Processors;

namespace WirelessRouterRebooter
{
    public sealed class Program
    {
        private static readonly int DriverTimeoutSeconds = 300;

        private static BotSettings botSettings;
        private static DebugSettings debugSettings;
        private static NuciLoggerSettings loggingSettings;
        private static IWebDriver webDriver;

        private static ILogger logger;

        private static void Main(string[] args)
        {
            botSettings = new BotSettings();
            debugSettings = new DebugSettings();
            loggingSettings = new NuciLoggerSettings();

            IConfiguration config = LoadConfiguration();
            config.Bind(nameof(BotSettings), botSettings);
            config.Bind(nameof(DebugSettings), debugSettings);
            config.Bind(nameof(NuciLoggerSettings), loggingSettings);

            ArgumentsCollection arguments = ParseArguments(args);
            RouterAccessInfo accessInfo = RetrieveAccessInfo(arguments);
            string deviceKey = ParseDeviceArgument(arguments);

            try
            {
                webDriver = WebDriverInitialiser.InitialiseAvailableWebDriver(debugSettings.IsDebugMode, DriverTimeoutSeconds);

                IServiceProvider serviceProvider = BuildServiceProvider(accessInfo, deviceKey);

                logger = serviceProvider.GetService<ILogger>();
                logger.Info(Operation.StartUp, $"Application started");

                Run(serviceProvider, accessInfo);
            }
            catch (Exception ex)
            {
                Environment.ExitCode = 1;

                HandleFailure(ex);
            }
            finally
            {
                QuitWebDriver();
            }
        }

        private static IServiceProvider BuildServiceProvider(RouterAccessInfo accessInfo, string deviceKey) => new ServiceCollection()
            .AddSingleton(botSettings)
            .AddSingleton(debugSettings)
            .AddSingleton(loggingSettings)
            .AddSingleton(accessInfo)
            .AddSingleton<ILogger, NuciLogger>()
            .AddSingleton(webDriver)
            .AddTransient<IWebProcessor, SeleniumWebProcessor>()
            .AddKeyedSingleton<IRouterProcessor, CompalCH7465VF>("ch7465vf")
            .AddKeyedSingleton<IRouterProcessor, TpLinkMR105Processor>("tl-mr105")
            .AddKeyedSingleton<IRouterProcessor, ZteF660>("f660")
            .AddSingleton(sp => sp.GetRequiredKeyedService<IRouterProcessor>(deviceKey))
            .AddSingleton<IBotService, BotService>()
            .BuildServiceProvider();

        private static ArgumentsCollection ParseArguments(string[] args)
        {
            ArgumentParser argumentsParser = new();
            argumentsParser.AddArgument("username", "The username for the router login", false, "admin");
            argumentsParser.AddArgument("password", "The password for the router login", false, "admin");
            argumentsParser.AddArgument("ip", "The custom router IP address", false, "");
            argumentsParser.AddArgument("router", "The router model (ch7465vf, f660, tl-mr105)", false, "ch7465vf");

            return argumentsParser.ParseArgs(args);
        }

        private static string ParseDeviceArgument(ArgumentsCollection arguments)
        {
            string device = arguments.Get<string>("router").ToLowerInvariant();

            if (device != "ch7465vf" &&
                device != "f660" &&
                device != "tl-mr105")
            {
                throw new ArgumentException($"Unknown device '{device}'. Valid values are: ch7465vf, f660, tl-mr105");
            }

            return device;
        }

        private static RouterAccessInfo RetrieveAccessInfo(ArgumentsCollection arguments) => new()
        {
            Username = arguments.Get<string>("username"),
            Password = arguments.Get<string>("password"),
            IpAddress = arguments.Get<string>("ip")
        };

        private static void Run(IServiceProvider serviceProvider, RouterAccessInfo accessInfo)
        {
            IBotService botService = serviceProvider.GetService<IBotService>();

            botService.Run(accessInfo);
        }

        private static void HandleFailure(Exception exception)
        {
            if (exception is AggregateException aggregateException)
            {
                foreach (Exception innerException in aggregateException.InnerExceptions)
                {
                    LogFatal(innerException);
                }
            }
            else
            {
                LogFatal(exception);
            }

            TryRunCrashAction(SaveCrashScreenshot);
            TryRunCrashAction(SaveCrashPage);
        }

        private static void LogFatal(Exception exception)
        {
            if (logger is null)
            {
                Console.Error.WriteLine(exception);

                return;
            }

            logger.Fatal(Operation.Unknown, OperationStatus.Failure, exception);
        }

        private static void TryRunCrashAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
            }
        }

        private static void QuitWebDriver()
        {
            try
            {
                webDriver?.Quit();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex);
            }
        }

        private static IConfiguration LoadConfiguration() => new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", true, true)
            .Build();

        private static void SaveCrashScreenshot()
        {
            if (webDriver is null ||
                !debugSettings.IsCrashScreenshotEnabled)
            {
                return;
            }

            string filePath = GetDebugFilePath(debugSettings.CrashScreenshotFileName);

            ((ITakesScreenshot)webDriver)
                .GetScreenshot()
                .SaveAsFile(filePath);
        }

        private static void SaveCrashPage()
        {
            if (webDriver is null ||
                !debugSettings.IsCrashPageEnabled)
            {
                return;
            }

            string filePath = GetDebugFilePath(debugSettings.CrashPageFileName);

            File.WriteAllText(filePath, webDriver.PageSource);
        }

        private static string GetDebugFilePath(string fileName)
        {
            string directory = Path.GetDirectoryName(loggingSettings.LogFilePath);

            return Path.Combine(directory, fileName);
        }
    }
}
