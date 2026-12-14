namespace SGIAA.Application.Contracts.Identity;

public interface IPasswordHasher
{
    string Hash(string senha);

    bool Verificar(string senha, string hash);
}
