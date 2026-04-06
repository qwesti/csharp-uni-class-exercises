using System.Text;
using System.Text.RegularExpressions;

Console.OutputEncoding = Encoding.UTF8;
static async Task<string> GetRequest(string url)
{
    HttpClient client = new HttpClient();
    var request = new HttpRequestMessage(HttpMethod.Get, url);
    request.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");

    HttpResponseMessage res = await client.SendAsync(request);

    string resStr = await res.Content.ReadAsStringAsync();

    return resStr;
}

static async Task GetCountry(string ip)
{
    string country = await GetRequest($"https://ipapi.co/{ip}/country/");
    Console.WriteLine(country);
}

static async Task GetTime()
{
    string html = await GetRequest("https://www.timeanddate.com/worldclock/bulgaria/sofia");
    string regex = @"class=h1>(.{1,10}) ";
    Regex regex1 = new Regex(regex);
    Match m = regex1.Match(html);

    Console.WriteLine(m.Groups[1].Value);
}

static async Task GetNews()
{
    string url = "https://www.mediapool.bg/";
    var httpClient = new HttpClient();
    var html = await httpClient.GetStringAsync(url);

    var htmlDoc = new HtmlAgilityPack.HtmlDocument();
    htmlDoc.LoadHtml(html);

    var newsItems = htmlDoc.DocumentNode.SelectNodes("//div[@class=\"c-article-item__content\"]");

    if (newsItems != null)
    {
        foreach (var item in newsItems)
        {
                var titleNode = item.SelectSingleNode(".//h3");
                var timeNode = item.SelectSingleNode(".//time");

                string title = titleNode?.InnerText.Trim() ?? "Без заглавие";
                string time = timeNode?.InnerText.Trim() ?? "Без време";

                Console.WriteLine($"- {time} - {title}");
        }
    }
    else
    {
        Console.WriteLine("Не са намерени новини.");
    }
}

await GetCountry("8.8.8.8");
await GetTime();
await GetNews();