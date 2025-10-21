
string filePath = "exemplo.txt";
string directoryPath = "C:\\Arquivos\\";


try {
    if (!Directory.Exists(directoryPath))
    {
        Directory.CreateDirectory(directoryPath);

    }
}
catch (Exception e) {
    Console.WriteLine(e.StackTrace);
    Console.WriteLine(e.Message);
}

var fullPath = Path.Combine(directoryPath, filePath);

//StreamReader sr = new StreamReader(fullPath);

//using (sr)
//{
//    string content = sr.ReadToEnd();
//    Console.WriteLine(content);
//}

StreamWriter sw = new StreamWriter(fullPath, append: true);

sw.WriteLine("Aqui eu adicionei uma linha no meu arquivo!");
sw.WriteLine("Aqui eu adicionei mais uma linha no meu arquivo!");
sw.Close();


StreamReader sreader = new StreamReader(fullPath);

using (sreader)
{
    string content = sreader.ReadToEnd();
    Console.WriteLine(content);
}

