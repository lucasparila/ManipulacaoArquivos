using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BibliotecaArquivo.Model
{
    public class Livro
    {
        private string Titulo {  get; set; }  
        private string Autor {  get; set; }
        private string Categoria { get; set; }

        public Livro(string titulo, string autor, string categoria)
        {
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
        }

        public string GetTitulo()
        {
            return Titulo;
        }

        public string GetAutor()
        {
            return Autor;
        }

        public string GetCategoria()
        {
            return Categoria;
        }
        public void SetTitulo(string titulo)
        {
            Titulo = titulo;
        }

        public void SetAutor(string autor)
        {
            Autor = autor;
        }

        public void SetGenero(string categoria)
        {
            Categoria = categoria;
        }



        public override string ToString()
        {
            return $"Titulo: {Titulo}\n" +
                $"Autor: {Autor}\n" +
                $"Categoria: {Categoria}";
        }
    }
}
