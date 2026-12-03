# CK.Object.Mixer

Configured object mixers for the parties of an application: a mixer processes an object again and again (its
"Processor", from CK.Object.Processor) until its output satisfies its "OutputCondition" (a predicate of
CK.Object.Predicate) or its "MaxProcessCount" is reached. The mixers of a party are configured with the party, and
created on demand.

## The "ObjectMixer" feature

The opt-in "ObjectMixer" party feature ([`ObjectMixerFeatureDriver`](ObjectMixerFeatureDriver.cs)) gives an
[`ObjectMixerFeature`](ObjectMixerFeature.cs) to every party that configures mixers: its section declares the feature
(the `"Local"` of a local party, the entry of a remote). Its model is
[`ObjectMixerFeatureConfiguration`](ObjectMixerFeatureConfiguration.cs): `"Assemblies"`, where the types are found, and
`"Mixers"`, the mixers by name.

```jsonc
"Local": {
  "ObjectMixer": {
    "Assemblies": { "Aliases": { "CK.Object.Mixer.Tests": "T" } },
    "Mixers": {
      "Number": {
        "Type": "ObjectMixer",
        "Processor": { "Type": "NegateDouble, T" },
        "OutputCondition": { "Type": "IsGreaterThan, T", "Value": 10 }
      }
    }
  }
}
```

Each mixer is a polymorphic typed configuration (the `TypedConfigurationBuilder` of CK.Configuration): its `"Type"`,
its processors and predicates are resolved in the `"Assemblies"` of the model at run time. The build can't describe
them (the types come from plugin assemblies): `"Mixers"` is an opaque section of the model, checked by the feature when
the party is set up.

`"Assemblies"` is a model (`"Default"`, the assembly of a type name without assembly, and `"Aliases"`, each allowed
assembly to its alias): it is read key by key from the own section of the party and the `"Defaults"` above it (the
aliases are the union of the levels, the nearest wins per assembly), and built by `AssemblyConfiguration.Create` of
CK.Configuration. A `"Defaults"` seals it with `"SealedSection": true` (CK.ConfigurationReader): a party below can't
change the assemblies (an error), what a dynamic party (a tenant, the instance of an opened template) relies on.

```jsonc
"Defaults": {
  "ObjectMixer": { "Assemblies": { "Default": "Acme.Mixers", "SealedSection": true } }
}
```

## Creating a mixer

[`ObjectMixerFactory`](ObjectMixerFactory.cs) (a scoped service) creates the mixers of a party:
`ObjectMixerFactory.Create<T>( party )` selects the first mixer whose output type is compatible with `T`,
`ObjectMixerFactory.Create<T>( party, name )` and `ObjectMixerFactory.Create( party, name )` select it by its name
(the `TryCreate` methods return null instead of throwing). A mixer ([`IObjectMixer<T>`](IObjectMixer{T}.cs),
[`ObjectMixer`](ObjectMixer.cs)) mixes an input with `MixAsync`: its result has the outputs, the rejected objects and
the total number of processes.

The mixers are ordered by output type, the most specific first: a mixer configured after a more general one is moved
before it (with a warning).
