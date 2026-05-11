using BibliotecaAPI.Domains;

namespace BibliotecaAPI.Interfaces
{
    public interface ILivroReposiory
    {
        List<Livro> listarLivros();

        // ? significa que o método pode retornar null
        // esse método pode retornar um Livro ou NADA

        Livro? listarLivroId(int id);

        Livro addLivro(Livro livro);

        bool updateLivro(int id, Livro livro);

        bool deleteLivro(int id);
    }
}
