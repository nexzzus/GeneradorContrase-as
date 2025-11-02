namespace GeneradorContraseñas.Web.Models;

public class PasswordModel
{
    public string LettersCapital { get; set; } = "ABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
    public string LetterSmall { get; set; } = "abcdefghijklmnñopqrstuvwxyz";
    public string Number { get; set; } = "0123456789";
    public string Symbol { get; set; } = "!@#$%^&*()_+-=[]{}|;:,.<>?";

    public bool UseCapital { get; set; } = true;
    public bool UseSmall { get; set; } = true;
    public bool UseNumber { get; set; } = true;
    public bool UseSymbol { get; set; } = true;

    public int Length { get; set; } = 12;

    public string Password { get; set; }
}