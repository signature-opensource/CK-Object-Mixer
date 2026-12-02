using CK.Core;
using Microsoft.Extensions.Configuration;

namespace CK.Object.Mixer;

/// <summary>
/// The configuration model of the "ObjectMixer" feature of a party (see <see cref="ObjectMixerFeatureDriver"/>).
/// <code>
/// "ObjectMixer": {
///   "Mixers": {
///     "Number": { "Type": "ObjectMixer", "Processor": { "Type": "NegateDouble, T" } }
///   }
/// }
/// </code>
/// </summary>
public sealed class ObjectMixerFeatureConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the mixers by name: each one is a polymorphic typed configuration (an <see cref="ObjectMixerConfiguration"/>,
    /// its processors and predicates) whose "Type" is resolved in the "Assemblies" of the party at run time. The build
    /// can't describe it (the types come from plugin assemblies): this is an opaque section, read by the feature.
    /// </summary>
    public IConfiguration? Mixers { get; init; }
}
