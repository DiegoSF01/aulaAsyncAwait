//ex 1
using System.Threading.Tasks;

string FileName;
do
{
    Console.Write("Qual o nome do arquivo: ");
    FileName = Console.ReadLine();
} while(string.IsNullOrWhiteSpace(FileName));

async Task DownloadFile(string fileName)
{
    Console.WriteLine($"Download do arquivo {fileName} iniciado!");

    for (int i = 0; i <= 100; i += 1)
    {
        await Task.Delay(30);
        downloadProgress(i);
    }

    Console.WriteLine($"Download do arquivo {fileName} finalizado!");

    void downloadProgress(int percentage)
    {
        Console.WriteLine($"Progresso do download: {percentage}%");
    }
}

await DownloadFile(FileName);

// ex 2
List<Arquivo> arquivos = new List<Arquivo>();

string quantidadeArquivosStr;
int quantidadeArquivos;
do
{
    Console.Write("Quantos arquivos deseja baixar: ");
    quantidadeArquivosStr = Console.ReadLine();
}while(!(int.TryParse(quantidadeArquivosStr, out quantidadeArquivos) && int.Parse(quantidadeArquivosStr) > 0));

string namefile;
double velocidadefile;
double sizefile;
int progresso1 = 0;

for (int i = 0; i < quantidadeArquivos; i++)
{
    do
    {
        Console.Write("Qual o nome do arquivo: ");
        namefile = Console.ReadLine();
    } while (string.IsNullOrWhiteSpace(namefile));

    string sizefileStr;
    do
    {
        Console.Write($"Qual o tamanho do arquivo {namefile} (em GB): ");
        sizefileStr = Console.ReadLine();
    } while (!double.TryParse(sizefileStr, out sizefile));

    string velocidadefileStr;
    do
    {
        Console.Write($"Qual a velocidade do arquivo {namefile} (em Mbps):");
        velocidadefileStr = Console.ReadLine();
    } while (!(double.TryParse(velocidadefileStr, out velocidadefile) && double.Parse(velocidadefileStr) > 0));

    arquivos.Add(new Arquivo(namefile, velocidadefile, sizefile, progresso1));
}

async Task arquivodownload()
{
    var downloads = new List<Task>();

    foreach (var arquivo in arquivos)
    {
        Console.WriteLine($"Download do arquivo {arquivo.NameFile} iniciado...");

        var download = arquivoprogresso(arquivo);

        downloads.Add(download);
    }

    await Task.WhenAll(downloads);

    Console.WriteLine($"Todos os {downloads.Count} arquivos foram baixados!");
}

async Task arquivoprogresso(Arquivo arquivo)
{
    double megabitsT = arquivo.SizeFile * 8000;
    double timeDown = (megabitsT / arquivo.VelocidadeFile) / 100;

    for(arquivo.Progresso = 0; arquivo.Progresso < 101; arquivo.Progresso++)
    {
        Console.WriteLine($"Download do {arquivo.NameFile}: {arquivo.Progresso}%");
        
        await Task.Delay(TimeSpan.FromSeconds(timeDown));
    }
}

await arquivodownload();

public class Arquivo
{
    public string NameFile { get; set; }
    public double VelocidadeFile { get; set; }
    public double SizeFile { get; set; }
    public int Progresso { get; set; }

    public Arquivo(string nameFile, double velocidadeFile, double sizeFile, int progresso)
    {
        NameFile = nameFile;
        VelocidadeFile = velocidadeFile;
        SizeFile = sizeFile;
        Progresso = progresso;
    }
}