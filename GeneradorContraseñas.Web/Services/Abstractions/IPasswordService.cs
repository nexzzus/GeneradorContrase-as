using GeneradorContraseñas.Web.Models;

namespace GeneradorContraseñas.Web.Services.Abstractions;

public interface IPasswordService
{
    public PasswordModel GeneratePassword(PasswordModel model);
}