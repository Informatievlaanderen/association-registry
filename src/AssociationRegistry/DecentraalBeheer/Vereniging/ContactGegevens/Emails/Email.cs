namespace AssociationRegistry.DecentraalBeheer.Vereniging.Emails;

using System.Text.RegularExpressions;
using Exceptions;
using Framework;

public record Email(string Waarde, string Beschrijving, bool IsPrimair)
    : Contactgegeven(Contactgegeventype.Email, Waarde, Beschrijving, IsPrimair)
{
    public static readonly Email Leeg = new(string.Empty, string.Empty, IsPrimair: false);

    // NonBacktracking: het patroon heeft geneste kwantoren, die met de standaard-engine exponentieel backtracken (ReDoS).
    private static readonly Regex EmailRegex = new(
        pattern: @"^([_-]*([a-z0-9]+[\.!#$%&'*+/=?^_`{|}~-]?){1,}[_-]*)@(([a-z0-9]+[\.-]?)*[a-z0-9]\.)+[a-z]{2,}$",
        RegexOptions.IgnoreCase | RegexOptions.NonBacktracking
    );

    public static Email Create(string? email) => Create(email, string.Empty, isPrimair: false);

    public static Email Create(string? email, string beschrijving, bool isPrimair)
    {
        if (string.IsNullOrEmpty(email))
            return Leeg;

        Throw<EmailHeeftEenOngeldigFormaat>.IfNot(MatchWithRegex(email));

        return new Email(email, beschrijving, isPrimair);
    }

    public static Email Hydrate(string email) => new(email, string.Empty, IsPrimair: false);

    private static bool MatchWithRegex(string email) => EmailRegex.IsMatch(email);
}
