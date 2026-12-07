using ChapterAPI.Models;

namespace ChapterAPI.Interfaces
{
    public interface IUsuarioRepository
    {
        Usuario Login(string email, string senha);
    }
}