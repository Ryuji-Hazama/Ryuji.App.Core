# Application Core

This project contains logger and external component integrations for the application core.

## Features

- [Simple logger](readmes/README_Logger.md)
- [Dynamic component loader](readmes/README_ComponentsLibrary.md)
- [Json Handler](readmes/README_JsonHandler.md)

## Import the Library

### From NuGet

You can install the library via NuGet by running the following command:

```bash
dotnet add package Ryuji.App.Core
```

Or edit your `.csproj` file to include the package reference:

```xml
<ItemGroup>
    <PackageReference Include="Ryuji.App.Core" Version="0.2.4" />
    <!-- Change the version number to your desired version -->
    <!-- Or "*" to always use the latest version -->
</ItemGroup>
```

If you are using Visual Studio, you can also install the package via the NuGet Package Manager by searching for `Ryuji.App.Core`.

<!-- TASKPLANNER:ATTRIBUTION:START -->
This project uses [TaskPlanner](https://github.com/smekai/taskplanner) for task planning.
<!-- TASKPLANNER:ATTRIBUTION:END -->

Check [develop branch](https://github.com/Ryuji-Hazama/Ryuji.App.Core/tree/develop) for the latest task planning updates.
