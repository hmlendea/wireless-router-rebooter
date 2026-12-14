# Program.cs — Entry Point

**File:** `Program.cs`
**Namespace:** `WirelessRouterRebooter`
**Class:** `Program` (sealed, static `Main`)

## Responsibility

Application bootstrap: configuration loading, CLI parsing, DI container construction, WebDriver initialisation, service execution, and graceful shutdown.

## Execution Flow

```text
Main(args)
├── LoadConfiguration() → IConfiguration
├── Bind settings: BotSettings, DebugSettings, NuciLoggerSettings
├── ParseArguments(args) → ArgumentsCollection
├── RetrieveAccessInfo() → RouterAccessInfo
├── ParseDeviceArgument() → deviceKey (validated)
├── try
│   ├── WebDriverInitialiser.InitialiseAvailableWebDriver(debugSettings.IsDebugMode, DriverTimeoutSeconds) → IWebDriver
│   ├── BuildServiceProvider(accessInfo, deviceKey) → IServiceProvider
│   ├── Resolve ILogger, log StartUp
│   └── Run(serviceProvider, accessInfo)
│       ├── Resolve IBotService
│       └── botService.Run(accessInfo)
│           ├── LogIn(accessInfo)
│           └── Reboot()
├── catch(Exception) → Environment.ExitCode = 1, HandleFailure(exception)
│   ├── LogFatal(exception) (or AggregateException inner exceptions)
│   ├── SaveCrashScreenshot()
│   └── SaveCrashPage()
└── finally → QuitWebDriver()
```

## Key Methods

| Method | Purpose |
|--------|---------|
| `Main(string[])` | Entry point; orchestrates entire lifecycle |
| `LoadConfiguration()` | Builds `ConfigurationBuilder` with `appsettings.json` (optional, reloadOnChange) |
| `ParseArguments(string[])` | Uses `NuciCLI.Arguments.ArgumentParser`; defines 4 args with defaults |
| `ParseDeviceArgument(ArgumentsCollection)` | Validates router key against `ch7465vf`, `f660`, `tl-mr105` |
| `RetrieveAccessInfo(ArgumentsCollection)` | Maps CLI args → `RouterAccessInfo` |
| `BuildServiceProvider(RouterAccessInfo, string)` | Builds the DI container with settings, access info, keyed router processors |
| `Run(IServiceProvider, RouterAccessInfo)` | Executes bot service |
| `HandleFailure(Exception)` | Logs fatal exception(s), then attempts crash artifacts |
| `LogFatal(Exception)` | Logs through `ILogger`, or writes to `Console.Error` when the logger is unavailable |
| `TryRunCrashAction(Action)` | Runs a crash artifact action without masking the original failure |
| `QuitWebDriver()` | Quits the WebDriver, suppressing shutdown exceptions |
| `SaveCrashScreenshot()` | If the WebDriver exists and `DebugSettings.IsCrashScreenshotEnabled`, saves WebDriver screenshot to log directory |
| `SaveCrashPage()` | If the WebDriver exists and `DebugSettings.IsCrashPageEnabled`, saves WebDriver page source to log directory |

`DriverTimeoutSeconds` (300) is passed to `InitialiseAvailableWebDriver` as the command and page-load timeout. Headless browsers on constrained hardware can take tens of seconds to present a WebDriver session, so the timeout must not be tight.

## DI Registrations

```csharp
new ServiceCollection()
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
```

- **Keyed singletons** for router processors enable runtime selection via `deviceKey`
- `IWebProcessor` is transient (new instance per resolution)
- `RouterAccessInfo` is singleton (same credentials for login + reboot)

## Argument Definitions

| Argument | Required | Default | Description |
|----------|----------|---------|-------------|
| `--username` | No | `admin` | Router login username |
| `--password` | No | `admin` | Router login password |
| `--ip` | No | `""` | Custom IP (overrides processor default) |
| `--router` | No | `ch7465vf` | Router model key |

## Error Handling

- `ArgumentException` for invalid router key (thrown during `ParseDeviceArgument`, before the `try` block, so it propagates as a process failure)
- `AggregateException` inner exceptions logged individually via `LogFatal`
- All other exceptions logged as `Fatal` with `OperationStatus.Failure`
- WebDriver initialisation failures are caught as well, so a driver that cannot start no longer leaves browser processes behind
- `Environment.ExitCode` is set to `1` on failure, so the process reports a non-zero exit code
- Crash screenshot saved when `DebugSettings.IsCrashScreenshotEnabled` and the WebDriver exists
- Crash page source dump saved when `DebugSettings.IsCrashPageEnabled` and the WebDriver exists
- Crash artifacts are skipped, not attempted, when WebDriver initialisation failed, so the original failure is reported without a secondary null-dereference error
- Crash artifacts are best-effort; their own exceptions are written to `Console.Error` and do not hide the original failure
- `QuitWebDriver()` is always called in the `finally` block, including when initialisation fails

## Dependencies

- `Microsoft.Extensions.Configuration` — JSON config binding
- `NuciCLI.Arguments` — CLI parsing
- `NuciWeb.Automation.Selenium.WebDriverInitialiser` — WebDriver factory
- `NuciLog` — `ILogger`, `NuciLogger`
- Custom: `BotSettings`, `DebugSettings`, `RouterAccessInfo`, `IBotService`, `IRouterProcessor`, `IWebProcessor`