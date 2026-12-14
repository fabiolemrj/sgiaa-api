namespace SGIAA.Application.Exceptions;

public class NaoEncontradoException : Exception
{
    public NaoEncontradoException(string recurso) : base($"{recurso} não encontrado.")
    {
    }
}
