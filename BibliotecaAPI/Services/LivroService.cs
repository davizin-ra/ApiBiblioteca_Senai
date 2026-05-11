using BibliotecaAPI.Domains;
using BibliotecaAPI.Interfaces;

namespace BibliotecaAPI.Services
{
    public class LivroService
    {
        private readonly ILivroReposiory _repository;

        public LivroService(ILivroReposiory reposiory)
        {
            _repository = reposiory;
        }

        public List<Livro> listarLivros()
        {
            return _repository.listarLivros();
        }

        public Livro? listarLivroId(int id)
        {
            return _repository.listarLivroId(id);
        }

        public Livro addLivro(Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.titulo))
            {
                throw new Exception("O título é obrigatório");
            }
            if (string.IsNullOrWhiteSpace(livro.autor))
            {
                throw new Exception("O autor é obrigatório");
            }
            if (livro.anoPublicacao <= 0)
            {
                throw new Exception("O ano de publicação é inválido");
            }

            return _repository.addLivro(livro);
        }

        public bool updateLivro(int id, Livro livro)
        {
            if (string.IsNullOrWhiteSpace(livro.titulo))
            {
                throw new Exception("O título é obrigatório");
            }
            if (string.IsNullOrWhiteSpace(livro.autor))
            {
                throw new Exception("O autor é obrigatório");
            }
            if (livro.anoPublicacao <= 0)
            {
                throw new Exception("O ano de publicação é inválido");
            }

            return _repository.updateLivro(id, livro);
        }

        public bool deleteLivro(int id)
        {
            return _repository.deleteLivro(id);
        }
    }
}
