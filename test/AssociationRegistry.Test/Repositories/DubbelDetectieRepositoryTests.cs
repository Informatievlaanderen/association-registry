namespace AssociationRegistry.Test.Repositories;

using AssociationRegistry.Framework;
using AssociationRegistry.Test.Common.AutoFixture;
using AutoFixture;
using Common.Framework;
using DecentraalBeheer.Vereniging.Exceptions;
using EventStore.ConflictResolution;
using FluentAssertions;
using MartenDb.Store;
using MartenDb.Transformers;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Persoonsgegevens;
using Resources;
using Xunit;

public class DubbelDetectieRepositoryTests
{
    [Fact]
    public async ValueTask With_Unknown_Aggregate_Id_Then_Throw_OngeldigBevestigingsToken()
    {
        var fixture = new Fixture().CustomizeDomain();
        var documentStore = await TestDocumentStoreFactory.CreateAsync(nameof(DubbelDetectieRepositoryTests));
        var session = documentStore.LightweightSession();
        var eventStore = new EventStore(
            session,
            new EventConflictResolver([], []),
            Mock.Of<IPersoonsgegevensProcessor>(),
            NullLogger<EventStore>.Instance
        );

        var sut = new DubbelDetectieRepository(eventStore);

        var exception = await Assert.ThrowsAsync<OngeldigBevestigingsToken>(() =>
            sut.Save(fixture.Create<string>(), session, fixture.Create<CommandMetadata>(), CancellationToken.None, [])
        );
        exception.Message.Should().Be(ExceptionMessages.OngeldigBevestigingsToken);
    }
}
