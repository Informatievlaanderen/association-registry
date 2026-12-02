namespace AssociationRegistry.Framework;

/// <summary>
///     Covariant view on <see cref="CommandEnvelope{TCommand}" />: a <c>CommandEnvelope&lt;VoegLocatieToeCommand&gt;</c>
///     is an <c>ICommandEnvelope&lt;ITargetsVereniging&gt;</c>, so one middleware can serve every command that shares an
///     interface.
/// </summary>
public interface ICommandEnvelope<out TCommand>
{
    TCommand Command { get; }
    CommandMetadata Metadata { get; }
}
