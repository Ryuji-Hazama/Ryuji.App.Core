namespace Ryuji.App.Core.Containers;

/// <summary>
/// Represents the JSON structure for the list of component configurations used by the component library.
/// </summary>
public class ComponentsJson
{
    /// <summary>
    /// The list of component configurations.
    /// </summary>
    public List<Component> Components { get; set; } = new List<Component>();
}

/// <summary>
/// Represents a single component configuration used by the component library.
/// </summary>
public class Component
{
    /// <summary>
    /// The name of the component.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// The assembly in which the component is defined.
    /// </summary>
    public string Assembly { get; set; } = string.Empty;
    /// <summary>
    /// The context in which the component operates.
    /// </summary>
    public string Context { get; set; } = string.Empty;
}

/// <summary>
/// Represents a dictionary entry for a component, including its name, parameters, and the component instance itself.
/// </summary>
public class ComponentDictionary
{
    /// <summary>
    /// The name of the component.
    /// </summary>
    public string Name { get; set; } = string.Empty;
    /// <summary>
    /// The parameters required to instantiate the component.
    /// </summary>
    public object[] Parameters { get; set; } = Array.Empty<object>();
    /// <summary>
    /// The instance of the component.
    /// </summary>
    public object Component { get; set; } = new object();
}