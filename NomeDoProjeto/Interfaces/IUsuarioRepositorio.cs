using NomeDoProjeto.Models;

namespace NomeDoProjeto.Interfaces
{
    public interface IUsuarioRepositorio
    {
        LoginViewModel Validar(string email, string senha);
    }
}
