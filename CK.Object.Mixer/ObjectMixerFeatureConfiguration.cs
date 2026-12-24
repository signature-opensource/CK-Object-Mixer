using CK.Core;
using System.Collections.Generic;

namespace CK.Object.Mixer;

/// <summary>
/// The configuration model of the "ObjectMixer" feature of a party (see <see cref="ObjectMixerFeatureDriver"/>).
/// <code>
/// "ObjectMixer": {
///   "Assemblies": { "Default": "Acme.Mixers", "Aliases": { "CK.Object.Mixer.Tests": "T" } },
///   "Mixers": {
///     "Number": { "Type": "ObjectMixer", "Processor": { "Type": "NegateDouble, T" } }
///   }
/// }
/// </code>
/// </summary>
[ConfigurationModel]
public sealed class ObjectMixerFeatureConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the assemblies where the "Type" of the mixers are resolved: read key by key along the levels (the own section
    /// of the party, then the "Defaults" above it). A "Defaults" seals them with <c>"SealedSection": true</c>.
    /// </summary>
    public ObjectMixerAssembliesConfiguration? Assemblies { get; init; }

    /// <summary>
    /// Gets the mixers by name: each one is a polymorphic typed configuration (an <see cref="ObjectMixerConfiguration"/>,
    /// its processors and predicates) whose "Type" is resolved in the <see cref="Assemblies"/> at run time. The build
    /// can't describe it (the types come from plugin assemblies): this is an opaque section, read by the feature.
    /// </summary>
    public ImmutableConfigurationSection? Mixers { get; init; }
}

/// <summary>
/// The assemblies of the "ObjectMixer" feature (see <see cref="ObjectMixerFeatureConfiguration.Assemblies"/>): the
/// <c>AssemblyConfiguration</c> of CK.Configuration.
/// </summary>
[ConfigurationModel]
public sealed class ObjectMixerAssembliesConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the default assembly: the assembly of a type name without assembly.
    /// </summary>
    public string? Default { get; init; }

    /// <summary>
    /// Gets the allowed assemblies: each assembly name to its alias (an empty alias is the name itself).
    /// </summary>
    public IReadOnlyDictionary<string, string> Aliases { get; init; } = new Dictionary<string, string>();
}
