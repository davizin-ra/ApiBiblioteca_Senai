using System.Text.Json;
using BibliotecaAPI.Domains;
using BibliotecaAPI.Interfaces;

namespace BibliotecaAPI.Repositories
{
    public class LivroRepository : ILivroReposiory
    {
        // caminho onde os livros serão salvos
        private readonly string _caminhoArquivo = "Data/livros.json";

        // implementando método de listar livros
        public List<Livro> listarLivros()
        {
            // usando try/catch para debug
            try
            {
                // validando existência do arquivo
                if (!File.Exists(_caminhoArquivo))
                {
                    return new List<Livro>();
                }

                // se o arquivo existir, get
                string json = File.ReadAllText(_caminhoArquivo);

                // converter json para lista
                // se for null, vai retornar vazia
                return JsonSerializer.Deserialize<List<Livro>>(json) ?? new List<Livro>();
            }
            catch
            {
                // se der erro retorna lista vasia
                return new List<Livro>();
            }
        }

        public Livro? listarLivroId(int id)
        {
            Livro livro = listarLivros().FirstOrDefault(livro => livro.id == id);

            return livro;
        }

        // salva a lista de livros no arquivo json
        private void salvar(List<Livro> livros)
        {
            // cria a pasta data caso ela não exista
            Directory.CreateDirectory("Data");

            // converte a lista para json e formata
            string json = JsonSerializer.Serialize(livros, new JsonSerializerOptions{ WriteIndented = true });

            // escreve json no arquivo
            File.WriteAllText(_caminhoArquivo, json);
        }

        public Livro addLivro(Livro livro)
        {
            // carrega a lista atual de livros
            List<Livro> livros = listarLivros();

            // gera ids automaticamente
            // se já ouver livros, pega o maior id e soma 1, se não id = 1
            // Any() - valida se existe algo
            livro.id = livros.Any() ? livros.Max(livro => livro.id) + 1 : 1;

            livros.Add(livro);
            salvar(livros);

            return livro;
        }

        public bool updateLivro(int id, Livro livroAtualizado)
        {
            // carregar a lista atual de livros
            List<Livro> livros = listarLivros();

            // busca o livro que possui o id informado
            Livro? livro = livros.FirstOrDefault(l => l.id == id);

            if (livro == null)
            {
                return false;
            }

            // atualiza os dados
            livro.titulo = livroAtualizado.titulo;
            livro.autor = livroAtualizado.autor;
            livro.anoPublicacao = livroAtualizado.anoPublicacao;
            livro.disponivel = livroAtualizado.disponivel;

            // salva as alterações
            salvar(livros);

            // retorna true indicando que atualizou com sucesso
            return true;
        }

        public bool deleteLivro(int id)
        {
            List<Livro> livros = listarLivros();

            Livro? livro = livros.FirstOrDefault(l => l.id == id);

            if (livro == null)
            {
                return false;
            }

            livros.Remove(livro);
            salvar(livros);

            return true;
        }
    }
}
