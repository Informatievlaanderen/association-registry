namespace AssociationRegistry.Test.Admin.Api.DecentraalBeheer.Verenigingen.Subtype.RequestMapping;

using AssociationRegistry.Admin.Api.WebApi.Verenigingen.Subtype.RequestModels;
using AssociationRegistry.CommandHandling.DecentraalBeheer.Acties.Subtype;
using AssociationRegistry.DecentraalBeheer.Vereniging;
using AssociationRegistry.DecentraalBeheer.Vereniging.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Koepels.Exceptions;
using AssociationRegistry.DecentraalBeheer.Vereniging.Subtypes.Subvereniging;
using AssociationRegistry.Resources;
using AutoFixture;
using Common.AutoFixture;
using FluentAssertions;
using Vereniging;
using Xunit;

public class To_WijzigSubtypeCommandTests
{
    [Fact]
    public void With_Subtype_Subvereniging_Then_We_Get_A_TeWijzigenSubtype_Command()
    {
        var fixture = new Fixture().CustomizeAdminApi();

        var request = new WijzigSubtypeRequest()
        {
            Subtype = VerenigingssubtypeCode.Subvereniging.Code,
            AndereVereniging = fixture.Create<VCode>(),
            Beschrijving = fixture.Create<string>(),
            Identificatie = fixture.Create<string>(),
        };

        var vCode = fixture.Create<VCode>();
        var command = request.ToWijzigSubtypeCommand(vCode, VCode.Create(request.AndereVereniging));
        command.Should().BeOfType(typeof(VerfijnSubtypeNaarSubverenigingCommand));

        command.VCode.Should().Be(vCode);
        command.HandelendeKoepel!.VCode.Should().Be(VCode.Create(request.AndereVereniging));
        command
            .SubverenigingVan.Beschrijving.Should()
            .BeEquivalentTo(SubverenigingBeschrijving.Create(request.Beschrijving));
        command
            .SubverenigingVan.Identificatie.Should()
            .BeEquivalentTo(SubverenigingIdentificatie.Create(request.Identificatie));
        command.SubverenigingVan.AndereVereniging.Should().Be(VCode.Create(request.AndereVereniging));
        command.SubverenigingVan.AndereVerenigingNaam.Should().BeEmpty();
    }

    [Fact]
    public void With_Namens_Another_Vereniging_Than_AndereVereniging_Then_Throws_NamensIsNietGemachtigdVoorVereniging()
    {
        var fixture = new Fixture().CustomizeAdminApi();

        var request = new WijzigSubtypeRequest()
        {
            Subtype = VerenigingssubtypeCode.Subvereniging.Code,
            AndereVereniging = "V0001001",
        };

        var toCommand = () => request.ToWijzigSubtypeCommand(fixture.Create<VCode>(), VCode.Create("V0001002"));

        toCommand
            .Should()
            .Throw<NamensIsNietGemachtigdVoorVereniging>()
            .WithMessage(ExceptionMessages.NamensIsNietGemachtigdVoorVereniging);
    }

    [Fact]
    public void With_Some_Null_Properties_Then_We_Get_A_TeWijzigenSubtype_Command()
    {
        var fixture = new Fixture().CustomizeAdminApi();

        var request = new WijzigSubtypeRequest()
        {
            Subtype = VerenigingssubtypeCode.Subvereniging.Code,
            AndereVereniging = null,
            Beschrijving = null,
            Identificatie = null,
        };

        var vCode = fixture.Create<VCode>();
        var namens = fixture.Create<VCode>();
        var command = request.ToWijzigSubtypeCommand(vCode, namens);
        command.Should().BeOfType(typeof(VerfijnSubtypeNaarSubverenigingCommand));

        command.VCode.Should().Be(vCode);
        command.HandelendeKoepel!.VCode.Should().Be(namens);
        command.SubverenigingVan.Beschrijving.Should().BeNull();
        command.SubverenigingVan.Identificatie.Should().BeNull();
        command.SubverenigingVan.AndereVereniging.Should().BeNull();
        command.SubverenigingVan.AndereVerenigingNaam.Should().BeEmpty();
    }

    [Fact]
    public void Without_Namens_Then_No_Koepel_Acts()
    {
        var fixture = new Fixture().CustomizeAdminApi();

        var request = new WijzigSubtypeRequest()
        {
            Subtype = VerenigingssubtypeCode.Subvereniging.Code,
            AndereVereniging = fixture.Create<VCode>(),
        };

        var command = request.ToWijzigSubtypeCommand(fixture.Create<VCode>(), namens: null);

        command.HandelendeKoepel.Should().BeNull();
        command.SubverenigingVan.AndereVereniging.Should().Be(VCode.Create(request.AndereVereniging));
    }
}
