using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        // List of example files hosted by Google (replace with your URLs)
        var urls = new List<string>
        {
            "https://www.google.com/images/branding/googlelogo/2x/googlelogo_color_272x92dp.png",
            "https://www.w3.org/WAI/ER/tests/xhtml/testfiles/resources/pdf/dummy.pdf",
            "https://jsonplaceholder.typicode.com/posts/1"
        };

        using var httpClient = new HttpClient();

        var tasks = new List<Task>();
        foreach (var url in urls)
        {
            tasks.Add(DownloadFileAsync(httpClient, url));
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("All files downloaded successfully!");
    }

    static async Task DownloadFileAsync(HttpClient client, string url)
    {
        try
        {
            Console.WriteLine($"Starting download: {url}");

            // Download data as byte array
            var data = await client.GetByteArrayAsync(url);

            // Extract filename from URL or generate one
            var fileName = Path.GetFileName(new Uri(url).LocalPath);
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = Guid.NewGuid().ToString();
            }

            // Save file to disk
            await File.WriteAllBytesAsync(fileName, data);

            Console.WriteLine($"Downloaded and saved as: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error downloading {url}: {ex.Message}");
        }
    }
}