# CK.Object.Mixer

Configured object mixers for the parties of an application: a mixer processes an object again and again (its
"Processor", from CK.Object.Processor) until its output satisfies its "OutputCondition" (a predicate of
CK.Object.Predicate) or its "MaxProcessCount" is reached. The mixers of a party are configured with the party, and
created on demand.

## The "ObjectMixer" feature

The opt-in "ObjectMixer" party feature ([`ObjectMixerFeatureDriver`](ObjectMixerFeatureDriver.cs)) gives an
[`ObjectMixerFeature`](ObjectMixerFeature.cs) to every party that configures mixers: its section declares the feature
(the `"Local"` of a local party, the entry of a remote). Its model is
[`ObjectMixerFeatureConfiguration`](ObjectMixerFeatureConfiguration.cs): `"Mixers"`, the mixers by name.

```jsonc
"Local": {
  "Assemblies": { "CK.Object.Mixer.Tests": "T" },
  "ObjectMixer": {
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
its processors and predicates are resolved in the `"Assemblies"` of the party at run time. The build can't describe
them (the types come from plugin assemblies): `"Mixers"` is an opaque section of the model, checked by the feature when
the party is set up. Read from a `"Defaults"` above the party, its `"Assemblies"` lookups are the ones of the
`"Defaults"`.

## Creating a mixer

[`ObjectMixerFactory`](ObjectMixerFactory.cs) (a scoped service) creates the mixers of a party:
`ObjectMixerFactory.Create<T>( party )` selects the first mixer whose output type is compatible with `T`,
`ObjectMixerFactory.Create<T>( party, name )` and `ObjectMixerFactory.Create( party, name )` select it by its name
(the `TryCreate` methods return null instead of throwing). A mixer ([`IObjectMixer<T>`](IObjectMixer{T}.cs),
[`ObjectMixer`](ObjectMixer.cs)) mixes an input with `MixAsync`: its result has the outputs, the rejected objects and
the total number of processes.

The mixers are ordered by output type, the most specific first: a mixer configured after a more general one is moved
before it (with a warning).
