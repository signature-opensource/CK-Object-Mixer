using CK.AppIdentity;
using CK.Core;
using Microsoft.Extensions.Configuration;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;

namespace CK.Object.Mixer;

/// <summary>
/// The opt-in "ObjectMixer" feature: the mixers of a party (<see cref="ObjectMixerFeature"/>), configured by the
/// <see cref="ObjectMixerFeatureConfiguration.Mixers"/> of its "ObjectMixer" section (the "Local" of a local party: the
/// <see cref="ApplicationIdentityService"/> and the <see cref="ITenantDomainParty"/>, the entry of a remote).
/// </summary>
[PartyFeature( "ObjectMixer" )]
public class ObjectMixerFeatureDriver : ApplicationIdentityFeatureDriver<ObjectMixerFeatureConfiguration>
{
    /// <summary>
    /// Initializes a new <see cref="ObjectMixerFeatureDriver"/>.
    /// </summary>
    /// <param name="s">The identity service.</param>
    public ObjectMixerFeatureDriver( ApplicationIdentityService s )
        : base( s )
    {
    }

    /// <summary>
    /// Creates the <see cref="ObjectMixerFeature"/> of the parties that configure mixers.
    /// </summary>
    /// <param name="context">Setup context.</param>
    /// <returns>True on success, false on error.</returns>
    protected override Task<bool> SetupAsync( FeatureLifetimeContext context )
    {
        bool success = true;
        if( IsAllowedFeature( ApplicationIdentityService ) && !Plug( context, ApplicationIdentityService ) )
        {
            success = false;
        }
        foreach( var p in ApplicationIdentityService.AllParties )
        {
            if( IsAllowedFeature( p ) )
            {
                success &= Plug( context, p );
            }
        }
        return Task.FromResult( success );
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="context">The teardown context.</param>
    /// <returns>The awaitable.</returns>
    protected override Task TeardownAsync( FeatureLifetimeContext context )
    {
        return Task.CompletedTask;
    }

    /// <summary>
    /// Creates the <see cref="ObjectMixerFeature"/> of a dynamic party that configures mixers.
    /// </summary>
    /// <param name="context">Setup context.</param>
    /// <param name="party">The dynamic party to initialize.</param>
    /// <returns>True on success, false on error.</returns>
    protected override Task<bool> SetupDynamicRemoteAsync( FeatureLifetimeContext context, IOwnedParty party )
    {
        if( IsAllowedFeature( party ) )
        {
            if( !Plug( context, party ) ) return Task.FromResult( false );
        }
        return Task.FromResult( true );
    }

    /// <summary>
    /// Does nothing.
    /// </summary>
    /// <param name="context">The teardown context.</param>
    /// <param name="party">The dynamic party to cleanup.</param>
    /// <returns>The awaitable.</returns>
    protected override Task TeardownDynamicRemoteAsync( FeatureLifetimeContext context, IOwnedParty party )
    {
        return Task.CompletedTask;
    }

    bool Plug( FeatureLifetimeContext context, IParty party )
    {
        var c = GetModel( party ).Mixers?.GetChildren().ToList();
        if( c != null )
        {
            if( c.Count == 0 )
            {
                context.Monitor.Warn( $"The \"ObjectMixer:Mixers\" of '{party.FullName}' are empty: no mixer." );
            }
            else
            {
                // The polymorphic configurations of the mixers: their "Type" is resolved in the "Assemblies" of the party,
                // from its own section (the "Local" of a local party: the root service or a tenant domain, the entry of a
                // remote) and the "Defaults" above it (AppIdentity checked them when it resolved the party).
                var own = party is ILocalParty local
                            ? local.LocalConfiguration.Features.Owner
                            : ((IRemoteParty)party).Configuration.Features.Owner;
                var assemblies = AssemblyConfiguration.Resolve( context.Monitor, own );
                if( assemblies == null ) return false;
                var builder = new TypedConfigurationBuilder( assemblies );
                ObjectMixerConfiguration.AddResolver( builder );
                var mixers = ImmutableArray.CreateBuilder<ObjectMixerFeature.Factory>( c.Count );
                bool success = true;
                foreach( var sub in c )
                {
                    var m = builder.Create<ObjectMixerConfiguration>( context.Monitor, sub );
                    if( m == null )
                    {
                        success = false;
                    }
                    else
                    {
                        AddMixer( context.Monitor, mixers, sub, m );
                    }
                }
                if( !success ) return false;
                party.AddFeature( new ObjectMixerFeature( party, mixers.ToImmutable() ) );
            }
        }
        return true;
    }

    static void AddMixer( IActivityMonitor monitor,
                          ImmutableArray<ObjectMixerFeature.Factory>.Builder mixers,
                          IConfigurationSection sub,
                          ObjectMixerConfiguration m )
    {
        int idx = mixers.Count;
        while( idx > 0 )
        {
            var previous = mixers[idx - 1].Initial;
            if( previous.OutputType == m.OutputType )
            {
                // This is not a warning: this shouldn't be invalid in strict mode: retrieving mixer by "magic string" is
                // always possible (even if it should be avoided but this is a matter of conception).
                monitor.Info( $"Mixer named '{m.Name}' cannot be differentiated from '{previous.OutputType}' by its OutputType. Both output '{m.OutputType:C}'. " +
                              $"It can only be retrieved by specifying its name. (In configuration '{ConfigurationPath.GetParentPath( sub.Path )}'.)" );
                break;
            }
            if( m.OutputType.IsAssignableFrom( previous.OutputType ) )
            {
                break;
            }
            --idx;
        }
        // If the mixer has moved, warn: in strict mode we want the configuration to be
        // ordered correctly so that decision order is "readable".
        if( idx < mixers.Count )
        {
            var next = mixers[idx];
            monitor.Warn( $"Mixer named '{m.Name}' that outputs type '{m.OutputType:C}' should appear before '{next.Name}' " +
                          $"(that outputs '{next.Initial.OutputType:C}'. Moving it. (In configuration '{ConfigurationPath.GetParentPath( sub.Path )}'.)" );
        }
        mixers.Insert( idx, new ObjectMixerFeature.Factory( m ) );
    }
}
