using System.Net;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        ModelContext database = new ModelContext();
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";

        XElement urlSet = new XElement(ns + "urlset");
        foreach (var id in database.Articles)
        {
            urlSet.Add(CreateUrlElement(ns, "https://studcrew.ru/Article/DetailArticle/" + id.Id, id.DateOfCreation.ToString("yyyy-MM-dd")));
        }
        string filePath = Directory.GetCurrentDirectory() + @"/sitemap/sitemap-article.xml";
        XDocument sitemap = new XDocument(urlSet);
        sitemap.Save(filePath);

        // Отправка файла на сервер
        Console.WriteLine("Начало копирования файла...");
        string localImagePath = Path.Combine(Directory.GetCurrentDirectory(), "sitemap", "sitemap-article.xml");
        string ftpServerUrl = "путь к ftp папке";
        string ftpUsername = "логин";
        string ftpPassword = "пароль";
        try
        {
            UploadImageToFtp(localImagePath, ftpServerUrl, ftpUsername, ftpPassword);
            Console.WriteLine("Фаил успешно загружено на хостинг!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        Console.WriteLine($"Карта сайта, сохраненная в {filePath}");
        Console.ReadKey();
    }
    static void UploadImageToFtp(string localFilePath, string ftpUrl, string username, string password)
    {
        if (!File.Exists(localFilePath))
        {
            throw new FileNotFoundException($"Файл не найден: {localFilePath}");
        }

        string fileName = Path.GetFileName(localFilePath);
        string fullFtpPath = $"{ftpUrl}{fileName}";

        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(fullFtpPath);
        request.Method = WebRequestMethods.Ftp.UploadFile;
        request.Credentials = new NetworkCredential(username, password);
        request.UseBinary = true;
        request.UsePassive = true;

        using (FileStream fileStream = File.OpenRead(localFilePath))
        using (Stream ftpStream = request.GetRequestStream())
        {
            fileStream.CopyTo(ftpStream);
        }

        using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
        {
            Console.WriteLine($"Статус загрузки: {response.StatusDescription}");
        }
    }
    static XElement CreateUrlElement(XNamespace ns, string loc, string lastmod)
    {
        return new XElement(ns + "url",
            new XElement(ns + "loc", loc),
            new XElement(ns + "changefreq", "monthly"),
            new XElement(ns + "priority", "0.600000"),
            new XElement(ns + "lastmod", lastmod));
    }
}