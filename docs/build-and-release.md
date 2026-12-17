# Build and Release

## Prerequisites

- .NET SDK 10.0+
- Git

## Build Commands

### Debug Build
```bash
dotnet build -c Debug
```

### Release Build
```bash
dotnet build -c Release
```

### Restore Dependencies
```bash
dotnet restore
```

### Clean
```bash
dotnet clean
```

## Run Commands

### Debug Run
```bash
dotnet run -- --username admin --password admin
```

### Release Run (from built binary)
```bash
dotnet run -c Release -- --username admin --password admin --router ch7465vf
```

### Direct Binary Execution
```bash
./bin/Release/net10.0/WirelessRouterRebooter --username admin --password admin
```

## Test Commands

### Run All Tests
```bash
dotnet test --no-build --verbosity normal
```

### Run with TRX Output
```bash
dotnet test --logger "trx;LogFileName=test_results.trx"
```

### Filter Tests
```bash
dotnet test --filter "FullyQualifiedName~UnitTests"
```

### Test Projects

The solution contains three NUnit test projects:

| Project | Scope | Framework |
| --- | --- | --- |
| `WirelessRouterRebooter.UnitTests` | Unit and package-contract tests | NUnit + Moq |
| `WirelessRouterRebooter.IntegrationTests` | Configuration and router-workflow integration | NUnit + Moq |
| `WirelessRouterRebooter.ArchitectureTests` | Coding, layout, dependency, and test-source conventions | ArchUnitNET + Roslyn |

## Release Process

Publishing a GitHub Release triggers the release workflow, which builds and uploads the release artefacts.

### GitHub Release Workflow

**File:** `.github/workflows/github-release.yml`

```yaml
name: GitHub Release
on:
  release:
    types: [ published ]

permissions:
  contents: write
```

### What the Release Workflow Does

1. Checks out the repository with full history
2. Determines the .NET version from `WirelessRouterRebooter/WirelessRouterRebooter.csproj`
3. Sets up the matching .NET SDK
4. Derives the version from the release tag (stripping the `v` prefix)
5. Normalises the `origin` remote URL to HTTPS
6. Builds the release artefacts through the shared release script from `hmlendea/dotnet-release-scripts`
7. Publishes the artefacts to the GitHub Release with `softprops/action-gh-release`

### Release Artefacts

The shared release script publishes self-contained builds for the subsequent runtime identifiers and packages them as `wireless-router-rebooter_<version>_<rid>.zip`:

- `linux-arm`
- `linux-arm64`
- `linux-x64`
- `osx-arm64`
- `osx-x64`
- `win-arm64`
- `win-x64`

## CI/CD Pipeline

**Files:** `.github/workflows/dotnet.yml`, `.github/workflows/security.yml`, `.github/workflows/github-release.yml`

### Triggers

| Workflow | Triggers |
|----------|----------|
| `.github/workflows/dotnet.yml` | Push to `master`, pull request to `master` |
| `.github/workflows/security.yml` | Push to `master`, pull request to `master`, weekly schedule (`0 0 * * 0`) |
| `.github/workflows/github-release.yml` | Published GitHub Release |

### Jobs

| Workflow | Job | Steps |
|----------|-----|-------|
| `.github/workflows/dotnet.yml` | `build` | Matrix: Linux (`ubuntu-latest`) and Windows (`windows-latest`) → Checkout → Determine .NET version → Setup .NET → Restore → Build → Test |
| `.github/workflows/security.yml` | `security-scan` | Checkout → Determine .NET version → Setup .NET → Restore → Check for vulnerable packages → CodeQL init → Build → CodeQL analyse |
| `.github/workflows/github-release.yml` | `release` | Checkout → Determine .NET version → Setup .NET → Extract version → Normalise remote → Build artefacts → Publish release assets |

### Workflow Details

```yaml
name: .NET
on:
  push:
    branches: [ master ]
  pull_request:
    branches: [ master ]

jobs:
  build:
    name: Build (${{ matrix.name }})
    runs-on: ${{ matrix.os }}
    strategy:
      fail-fast: false
      matrix:
        include:
          - os: ubuntu-latest
            name: Linux
          - os: windows-latest
            name: Windows

    steps:
    - uses: actions/checkout@v7

    - name: Determine the .NET version
      id: dotnet
      shell: bash
      run: |
        TARGET_FRAMEWORK="$(sed -n 's|.*<TargetFramework>\(.*\)</TargetFramework>.*|\1|p' WirelessRouterRebooter/WirelessRouterRebooter.csproj | head -n 1)"

        if [[ -z "${TARGET_FRAMEWORK}" ]]; then
          echo 'ERROR: Could not determine the target framework from WirelessRouterRebooter/WirelessRouterRebooter.csproj.' >&2
          exit 1
        fi

        DOTNET_VERSION="${TARGET_FRAMEWORK#net}"
        echo "version=${DOTNET_VERSION}" >> "$GITHUB_OUTPUT"

    - name: Setup .NET
      uses: actions/setup-dotnet@v5
      with:
        dotnet-version: ${{ steps.dotnet.outputs.version }}.x

    - name: Restore dependencies
      run: dotnet restore

    - name: Build
      run: dotnet build --no-restore

    - name: Test
      run: dotnet test --no-build --verbosity normal
```

### Security Workflow

**File:** `.github/workflows/security.yml`

```yaml
name: Security
on:
  push:
    branches: [ master ]
  pull_request:
    branches: [ master ]
  schedule:
    - cron: '0 0 * * 0'

jobs:
  security-scan:
    name: Security Scan
    runs-on: ubuntu-latest
    permissions:
      security-events: write
      contents: read
```

The workflow restores dependencies, reports vulnerable direct and transitive NuGet packages with `dotnet list package --vulnerable --include-transitive`, and uploads CodeQL `csharp` analysis results to GitHub Code Scanning. The `security-events: write` permission is required for that upload, so the repository must be public or use GitHub Advanced Security.

### Artifacts

No artifacts currently uploaded. Consider adding:
- Built binary for download
- Test results (TRX)
- Code coverage report

## Versioning

- Target framework: `net10.0`
- Version managed by release script
- No `Directory.Build.props` — version in `.csproj` or inferred

## Dependencies

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| `Microsoft.Extensions.Configuration` | 11.0.1 | Config binding |
| `Microsoft.Extensions.Configuration.Binder` | 11.0.1 | Object binding |
| `Microsoft.Extensions.Configuration.FileExtensions` | 11.0.1 | File config source |
| `Microsoft.Extensions.Configuration.Json` | 11.0.1 | JSON config |
| `Microsoft.Extensions.DependencyInjection` | 11.0.1 | DI container |
| `NuciCLI.Arguments` | 1.0.3 | CLI parsing |
| `NuciLog` | 1.2.6 | Logging |
| `NuciLog.Core` | 3.1.3 | Logging core |
| `NuciWeb` | 4.1.1 | Web automation core |
| `NuciWeb.Automation` | 1.1.0 | Automation abstraction |
| `NuciWeb.Automation.Selenium` | 1.0.5 | Selenium implementation |

### Updating Dependencies

Dependency updates are automated by [Dependabot](https://github.com/hmlendea/wireless-router-rebooter/blob/master/.github/dependabot.yml), which opens pull requests for NuGet package updates on a weekly schedule.

Manual updates:

```bash
dotnet list package --outdated
dotnet add package <PackageName> --version <Version>
```

## Publishing

### Self-Contained (Single File)

```bash
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
```

### Framework-Dependent

```bash
dotnet publish -c Release -r linux-x64 --self-contained false
```

### Supported Runtimes

| RID | Platform |
|-----|----------|
| `linux-arm` | Linux ARM |
| `linux-arm64` | Linux ARM64 |
| `linux-x64` | Linux x64 |
| `osx-arm64` | macOS ARM64 |
| `osx-x64` | macOS x64 |
| `win-arm64` | Windows ARM64 |
| `win-x64` | Windows x64 |

## Troubleshooting

### Build Fails: .NET SDK Not Found
```bash
# Install .NET 10 SDK
# Or use global.json to pin version
```

### WebDriver Issues
- Ensure browser (Chrome/Firefox) installed
- `debugSettings.isDebugMode: true` for visible browser
- Check Selenium version compatibility
- Session creation can take tens of seconds on constrained hardware; the driver timeout is 300 seconds
- If the run fails, the process now quits its WebDriver and exits non-zero, so check the process exit code and the log rather than assuming the browser is still starting

### Release Workflow Fails
- Verify the `hmlendea/dotnet-release-scripts` repository is accessible
- Check that the release workflow has `contents: write` permission
- Ensure the release tag is a semantic version prefixed with `v`
- Confirm the release assets glob matches the artefacts in `WirelessRouterRebooter/bin/Release/`

## Adding Tests

1. Add a fixture to the narrowest existing project:
   - `WirelessRouterRebooter.UnitTests` for a single production subject with mocked dependencies
   - `WirelessRouterRebooter.IntegrationTests` for cross-component workflows
   - `WirelessRouterRebooter.ArchitectureTests` for repository-wide conventions

2. Name the fixture after its subject and suffix it with `Tests` (for example `RouterAccessInfoTests`). Test methods use the `Given[x]_When[y]_Then[z]` form, and the NUnit constraint model (`Assert.That`) is mandatory.

3. Run the tests:
   ```bash
   dotnet test
   ```