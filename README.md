# Application Core

![NuGet Version](https://img.shields.io/nuget/v/Ryuji.App.Core)
![NuGet Prerelease](https://img.shields.io/nuget/vpre/Ryuji.App.Core)
![NuGet Downloads](https://img.shields.io/nuget/dt/Ryuji.App.Core)
![GitHub Last Commit](https://img.shields.io/github/last-commit/Ryuji-Hazama/Ryuji.App.Core)

This project contains logger and external component integrations for the application core.

- [Application Core](#application-core)
  - [Features](#features)
  - [Overview](#overview)
    - [Dynamic Component Loader](#dynamic-component-loader)
    - [Csv Handler](#csv-handler)
    - [JSON Helper](#json-helper)
    - [Simple Logger](#simple-logger)
  - [Import the Library](#import-the-library)
    - [From NuGet](#from-nuget)
  - [See Also](#see-also)

## Features

- [Dynamic component loader](https://github.com/Ryuji-Hazama/Ryuji.App.Core/blob/master/docs/README_ComponentsLibrary.md)
- [Csv Handler](https://github.com/Ryuji-Hazama/Ryuji.App.Core/blob/master/docs/README_CsvHandler.md)
- [Json Helper](https://github.com/Ryuji-Hazama/Ryuji.App.Core/blob/master/docs/README_JsonHelper.md)
- [Simple logger](https://github.com/Ryuji-Hazama/Ryuji.App.Core/blob/master/docs/README_Logger.md)

## Overview

`Ryuji.App.Core` is a library that provides basic core functionalities for applications, such as logging, component management, and data handling.

### Dynamic Component Loader

The dynamic component loader allows you to load and manage components at runtime, providing flexibility and extensibility to your application.

- You can dynamically load components at runtime.
- This allows for modular design and easier maintenance of your application.

### Csv Handler

The CSV handler provides utilities for reading and writing CSV files, making it easier to work with tabular data.

- Simplifies CSV file operations.
- Provides helper methods for common CSV tasks.

### JSON Helper

The JSON helper provides utilities for working with JSON data, making it easier to serialize and deserialize objects.

- Simplifies JSON serialization and deserialization.
- Provides helper methods for common JSON operations.

### Simple Logger

The simple logger offers a straightforward way to log messages within your application, helping you track events and debug issues.

- Supports different log levels (e.g., `INFO`, `WARN`, `ERROR`).
- Allows easy integration into your application for consistent logging.
- *You can see logging best practices in the link provided in the [See Also](#see-also) section. (Based on my Python logging library)*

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

## See Also

- [Logging Best Practices](https://github.com/Ryuji-Hazama/MapleTree/blob/main/readmes/LoggingBestPractice.md)

<!-- TASKPLANNER:ATTRIBUTION:START -->
This project uses [TaskPlanner](https://github.com/smekai/taskplanner) for task planning.
<!-- TASKPLANNER:ATTRIBUTION:END -->

Check [develop branch](https://github.com/Ryuji-Hazama/Ryuji.App.Core/tree/develop) for the latest task planning updates.
