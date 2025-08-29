using System.Net.Http.Headers;
using System.Text.Json.Serialization;
using NetCoreAI_Project_03_RapidApi.ViewModels;
using Newtonsoft.Json;
var client = new HttpClient();
List<ApiSeriesViewModel> apiSeriesViewModels = new List<ApiSeriesViewModel>();
var request = new HttpRequestMessage
{
    Method = HttpMethod.Get,
    RequestUri = new Uri("https://imdb-top-100-movies.p.rapidapi.com/"),
    Headers =
    {
        { "x-rapidapi-key", "09d0731170mshef1f71095aeb54fp13edd3jsn4f30fcd72220" },
        { "x-rapidapi-host", "imdb-top-100-movies.p.rapidapi.com" },
    },
};
using (var response = await client.SendAsync(request))
{
    response.EnsureSuccessStatusCode();
    var body = await response.Content.ReadAsStringAsync();
    apiSeriesViewModels=JsonConvert.DeserializeObject<List<ApiSeriesViewModel>>(body);
    foreach (var series in apiSeriesViewModels)
    {
        Console.WriteLine(series.rank+ "-"+ series.title + "-Film Puanı:"+ series.rating+"-Yapım Yılı:"+series.year);
    }
}
Console.ReadLine();