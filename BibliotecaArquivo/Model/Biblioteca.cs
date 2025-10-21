using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaArquivo.Model
{
    public class Biblioteca
    {
        private List<Livro> biblioteca;

        public Biblioteca()
        {
            biblioteca = new List<Livro>();
        }

        public void AdicionarLivro(Livro livro)
        {
            biblioteca.Add(livro);
        }

        public void RemoverLivro(Livro livro)
        {
            biblioteca.Remove(livro);
        }

        public void PopularLista(List<Livro> livros)
        {
            foreach(var l in livros)
            {
                biblioteca.Add(l);
            }
        }

        public Livro BuscarLivroTitulo(string titulo)
        {
            foreach (Livro v in biblioteca)
            {
                if (v.GetTitulo() == titulo)
                {
                    return v;
                }
            }
            return null;
        }

        public List<Livro> ExibirLivros()
        {
            return biblioteca.ToList();
        }

        public void AtualizarLivro(Livro livro, string titulo, string autor, string categoria)
        {
            livro.SetTitulo(titulo);
            livro.SetAutor(autor);
            livro.SetGenero(categoria);
        }
    }
}
