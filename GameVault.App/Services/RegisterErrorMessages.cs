using System;
using System.Collections.Generic;
using System.Text;

namespace GameVault.App.Services
{
    /// <summary>
    /// Translates the error codes of api/auth/register and api/profile into Dutch messages for the user.
    /// </summary>
    public static class RegisterErrorMessages
    {
        public static string ToMessage(IEnumerable<string> codes) => string.Join(Environment.NewLine, codes.Select(Translate).Distinct());

        private static string Translate(string code) => code switch
        {
            "DuplicateEmail" => "Er bestaat al een account met dit e-mailadres.",
            "Email" or "InvalidEmail" or "InvalidUserName" => "Vul een geldig e-mailadres in.",
            "PasswordMismatch" => "Huidig wachtwoord is onjuist.",
            "PasswordTooShort" => "Het wachtwoord moet minstens 8 tekens lang zijn.",
            "PasswordRequiresDigit" => "Het wachtwoord moet minstens één cijfer bevatten.",
            "PasswordRequiresLower" => "Het wachtwoord moet minstens één kleine letter bevatten.",
            "PasswordRequiresUpper" => "Het wachtwoord moet minstens één hoofdletter bevatten.",
            "PasswordRequiresNonAlphanumeric" => "Het wachtwoord moet minstens één speciaal teken bevatten.",
            "FirstName" or "LastName" => "Controleer je voornaam en achternaam (maximaal 100 tekens).",
            _ => "Dat is niet gelukt. Controleer je gegevens."
        };
    }
}