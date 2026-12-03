namespace AssociationRegistry.Test.Projections.Scenario.KorteNaamWerdGewijzigd.Vzer;

using AutoFixture;
using DecentraalBeheer.Vereniging;

/// <summary>The korte naam was changed with vr-namens: on behalf of a koepel.</summary>
public class KorteNaamWerdGewijzigdNamensScenario : KorteNaamWerdGewijzigdScenario, INamensScenario
{
    public KorteNaamWerdGewijzigdNamensScenario()
    {
        Namens = AutoFixture.Create<VCode>().Value;
    }

    public string Namens { get; }
}
