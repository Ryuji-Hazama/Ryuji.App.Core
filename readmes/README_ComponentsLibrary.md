# Components Library

&nbsp;&nbsp;&nbsp;&nbsp;The Components Library provides a way to manage and access components within the application. It allows you to retrieve components by name and optionally pass parameters to their constructors. The library ensures that existing components are reused when possible, avoiding unnecessary instantiations.

- [Components Library](#components-library)
  - [Usage](#usage)
    - [Use Instances](#use-instances)
    - [Configuration](#configuration)
    - [Initialization](#initialization)
  - [Tips](#tips)
    - [Project File](#project-file)
      - [Collaborator Project File Configuration](#collaborator-project-file-configuration)
      - [Main Project File Configuration](#main-project-file-configuration)

## Usage

To get a component from the library, use the `GetComponent` method:

```csharp
T GetComponent<T>(
    string component_name,
    object[]? parameters
)
```

|Parameter|Type|Default|Description|
|---|---|---|---|
|`component_name`|`string`|N/A|The name of the component to retrieve.|
|`parameters`|`object[]?`|`null`|Optional parameters to pass to the component's constructor.|

- The library will first check if an existing component with the same name and parameters exists.
  - If found, it will return the existing instance.
  - Otherwise, it will create a new instance and add it to the list of existing components.

### Use Instances

&nbsp;&nbsp;&nbsp;&nbsp;When you work with other project team or outside collaborators, you can receive and use only its instances through the Components Library. This ensures that the components are properly managed and reused, avoiding unnecessary instantiations and maintaining consistency across the application.

```csharp
using Ryuji.App.Core.Component;

IComponentsLibrary library = new ComponentsLibrary();
ICollabLibrary collab_instance = library.GetComponent<ICollabLibrary>("CollabLibraryComponent", new object[] { param1, param2 });
```

### Configuration

&nbsp;&nbsp;&nbsp;&nbsp;`Components Library` finds component assembly file and its configurations from the configuration file specified in `App.json` at the root of the application.

Example `App.json` configuration:

```json
{
    "App": {
        "AssemblyPath": "Path/To/Your/Assembly/Directory",
        "ComponentsList": "Path/To/Your/Components/List.json"
    }
}
```

&nbsp;&nbsp;&nbsp;&nbsp;You need to configure components in the configuration file specified in `App.json` file (in this case, `Path/To/Your/Components/List.json`).

Example `Components List.json` configuration:

```json
{
    "Components": [
        {
            "Name": "ComponentName",
            "Assembly": "Path/To/Your/Assembly/ComponentAssembly.dll",
            "Context": "Path/To/Your/Context/Directory"
        },
        {
            "Name": "AnotherComponentName",
            "Assembly": "Path/To/Your/Assembly/AnotherComponentAssembly.dll",
            "Context": "Path/To/Your/Context/Directory"
        }
    ]
}
```

### Initialization

You can initialize the components specified in `Path/To/Your/Components/List.json` using the Components Library.

```csharp
IComponentName component = App.Core.Component.ComponentLibrary.GetComponent<IComponentName>("ComponentName", new object[] { param1, param2 });
```

## Tips

### Project File

&nbsp;&nbsp;&nbsp;&nbsp;You can automate copying the necessary component assemblies to the output directory by configuring your project file. This ensures that all required components are available at runtime without manual intervention.

&nbsp;&nbsp;&nbsp;&nbsp;In this README, we will use `Assembly` directory for gather all component assemblies that need to be copied to the output directory, and read them from `<ApplicationRoot>/AppData/bin` at runtime.

#### Collaborator Project File Configuration

&nbsp;&nbsp;&nbsp;&nbsp;To copy the built component assembly to the output directory after buildding, you can add the following configuration to your project file (`.csproj`):

```xml
<!-- Copy built DLL to Assembly directory -->
<Target Name="CopyComponentAssemblies" AfterTargets="Build">
    <Copy
        SourceFiles="$(OutputPath)CollabLibrary.dll"
        DestinationFolder="../Assembly/AppData/bin"
        SkipUnchangedFiles="true"
        Condition="Exists('$(OutputPath)CollabLibrary.dll')"
    />
</Target>
```

#### Main Project File Configuration

&nbsp;&nbsp;&nbsp;&nbsp;To copy all component assemblies from the `Assembly` directory to the output directory after building, you can add the following configuration to your main project file (`.csproj`):

```xml
<!-- Copy component assemblies to output directory -->
<Target Name="CopyComponentAssemblies" AfterTargets="Build">
    <ItemGroup>
        <AssemblyPath Include="../Assembly/AppData/bin/*.dll" />
    </ItemGroup>
    <Copy
        SourceFiles="@(AssemblyPath)"
        DestinationFolder="$(OutputPath)/AppData/bin"
        SkipUnchangedFiles="true"
        Condition="@(AssemblyPath) != ''"
    />
</Target>
```

or simply:

```xml
<ItemGroup>
    <None Update="../Assembly/AppData/bin/*.dll">
        <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
</ItemGroup>
```
