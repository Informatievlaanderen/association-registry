namespace AssociationRegistry.Test.Scheduled.Host.Messaging;

using System.Reflection;
using AssociationRegistry.Scheduled.Host.Infrastructure.Extensions;
using FluentAssertions;
using Hosts.Configuration.ConfigurationBindings;
using Weasel.Postgresql.Tables;
using Wolverine;
using Wolverine.Postgresql.Transport;

/// <summary>
///     Postgres cuts an identifier at 63 bytes. Wolverine builds its table and key names from the queue name, and at the
///     next start it no longer recognises the cut name: it creates the key again and the host does not start
///     (42P07 "relation pkey_wolverine_queue_..._s already exists").
/// </summary>
public class PostgresqlQueueNamesTests
{
    private const int PostgresMaxIdentifierLength = 63;

    [Fact]
    public void Every_Table_And_Key_Name_Of_A_Queue_Fits_In_A_Postgres_Identifier()
    {
        var queues = ConfiguredQueues();

        queues.Should().NotBeEmpty();

        var identifiers = queues
            .SelectMany(queue => new[] { Table(queue, "QueueTable"), Table(queue, "ScheduledTable") })
            .SelectMany(table =>
                new[] { table.Identifier.Name, table.PrimaryKeyName }.Concat(table.Indexes.Select(index => index.Name))
            )
            .ToArray();

        identifiers.Should().OnlyContain(identifier => identifier.Length <= PostgresMaxIdentifierLength);
    }

    /// <summary>Wolverine keeps the tables of a queue internal: read them, so the test checks the names Wolverine really uses.</summary>
    private static Table Table(PostgresqlQueue queue, string propertyName)
    {
        var property = typeof(PostgresqlQueue).GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
        );

        property.Should().NotBeNull($"Wolverine names the table of a queue {nameof(PostgresqlQueue)}.{propertyName}");

        return (Table)property!.GetValue(queue)!;
    }

    private static PostgresqlQueue[] ConfiguredQueues()
    {
        var options = new WolverineOptions();

        // The test only reads the configuration and never connects: no credentials needed.
        WolverineExtensions.Configure(
            options,
            new PostgreSqlOptionsSection { Host = "localhost", Database = "verenigingsregister" }
        );

        return options.Transports.GetOrCreate<PostgresqlTransport>().Queues.ToArray();
    }
}
