using System.Text;
using GeneradorContraseñas.Web.Models;
using GeneradorContraseñas.Web.Services.Abstractions;

namespace GeneradorContraseñas.Web.Services.Implementations;

public class PasswordService: IPasswordService
{
    public PasswordModel GeneratePassword(PasswordModel model)
    {
        string chars = "";

        if (model.UseCapital) chars += model.LettersCapital;
        if (model.UseSmall) chars += model.LetterSmall;
        if (model.UseNumber) chars += model.Number;
        if (model.UseSymbol)  chars += model.Symbol;

        if (string.IsNullOrEmpty(chars))
        {
            model.Password = "";
            return model;
        }
        
        StringBuilder password = new StringBuilder();
        Random random = new Random();
        for (int i = 0; i < model.Length; i++)
        {
            int index = random.Next(chars.Length);
            password.Append(chars[index]);
        }
        model.Password = password.ToString();
        return model;
    }
}