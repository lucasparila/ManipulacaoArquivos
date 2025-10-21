using BibliotecaArquivo.Model;
Biblioteca biblioteca = new Biblioteca();


string filePath = "livros.txt";
string directoryPath = @"\Users\Lucas\source\repos\ManipulacaoArquivos\BibliotecaArquivo\Persistencia\File";
var fullPath = Path.Combine(directoryPath, filePath);
List<Livro> livros = new List<Livro>();

void CarregarDoArquivo()
{
    try
    {
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);

        }

        if (File.Exists(fullPath))
        {

            StreamReader sr = new StreamReader(fullPath);

            while (!sr.EndOfStream)
            {
                string content = sr.ReadLine()!;
                string[] partes = content.Split(';');
                livros.Add(new Livro(partes[0], partes[1], partes[2]));
            }
            sr.Close();
            biblioteca.PopularLista(livros);
           
        }

    }
    catch (Exception e)
    {
        Console.WriteLine(e.StackTrace);
        Console.WriteLine(e.Message);
    }

}

void SalvarNoArquivo()
{
    StreamWriter sw = new StreamWriter(fullPath);
    List<Livro> l = biblioteca.ExibirLivros();

    foreach (Livro livro in l)
    {
        sw.WriteLine($"{livro.GetTitulo()};{livro.GetAutor()};{livro.GetCategoria()}");
    }
    sw.Close();
}

void CadastrarLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o Título do Livro: ");
    string titulo = Console.ReadLine()!;
    Console.WriteLine("Digite o Autor do Livro: ");
    string autor = Console.ReadLine()!;
    Console.WriteLine("Digite a Categoria do Livro: ");
    string categoria = Console.ReadLine()!;

    Livro livro = new Livro(titulo, autor, categoria);
    biblioteca.AdicionarLivro(livro);

    Console.Clear();
    Console.WriteLine("Livro adicionado com sucesso!");
    Console.ReadKey();
}
void ExibirLivros()
{
    List<Livro> livros = biblioteca.ExibirLivros();
    Console.Clear();
    foreach (var livro in livros)
    {
        Console.WriteLine("_______________________");
        Console.WriteLine(livro);
        Console.WriteLine("_______________________");
    }
    Console.ReadKey();
}

void RemoverLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o Título do livro: ");
    string titulo = Console.ReadLine()!;
    Livro livro = biblioteca.BuscarLivroTitulo(titulo);
    if(livro == null)
    {
        Console.WriteLine("Livro não encontrado");
    }
    else
    {
        biblioteca.RemoverLivro(livro);
        Console.WriteLine("Livro removido com sucesso!");
    }
}

void AtualizarLivro()
{
    Console.Clear();
    Console.WriteLine("Digite o Título do livro a ser atualizado: ");
    string titulo = Console.ReadLine()!;
    Livro livro = biblioteca.BuscarLivroTitulo(titulo);
    if(livro == null)
    {
        Console.WriteLine("Livro não encontrado");
    }
    else
    {
        Console.WriteLine("Digite o novo Título: ");
        titulo = Console.ReadLine()!;
        Console.WriteLine("Digite o novo autor: ");
        string autor = Console.ReadLine()!;
        Console.WriteLine("Digite a nova categoria: ");
        string categoria = Console.ReadLine()!;
        biblioteca.AtualizarLivro(livro, titulo, autor, categoria);
        Console.Clear();
        Console.WriteLine("Livro atualizado com sucesso!");
        Console.ReadKey();

    }

}

string option;
CarregarDoArquivo();
do
{
    Console.Clear();
    Console.WriteLine("1 - Cadastrar Livro");
    Console.WriteLine("2 - Exibir Livros");
    Console.WriteLine("3 - Remover Livro");
    Console.WriteLine("4 - Atualizar Livro");
    Console.WriteLine("0 - Sair");
    option = Console.ReadLine()!;

    switch (option)
    {
        case "1":
            CadastrarLivro();
            break;
        case "2":
            ExibirLivros();
            break;
        case "3":
            RemoverLivro();
            break;
        case "4":
            AtualizarLivro();
            break;
        case "0":
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Escolha uma opção válida");
            break;
    }
       
} while (option != "0");

SalvarNoArquivo();

