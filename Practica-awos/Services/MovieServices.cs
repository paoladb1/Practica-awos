using Practica_awos.Models;
using System.Text.Json;

namespace Practica_awos.Services
{
    public class MovieServices
    {
        private readonly HttpClient _httpClient;
        private readonly string _apikey;
        public MovieServices (IConfiguration configuration)
        {
            _httpClient = new HttpClient ();
            _apikey = configuration["TMDB:Apikey"];
            _httpClient.BaseAddress = new Uri(configuration["TMDB:Baseurl"]);
        }

        public List<Movie> Results { get; private set; }

        public async Task<List<Movie>> GetPopularMovies()
        {
            var url = $"https://api.themoviedb.org/3/movie/popular?api_key={_apikey}$languagues=es-MX";
            var response = await _httpClient.GetAsync (url);

            response .EnsureSuccessStatusCode ();
            var json = await response.Content.ReadAsStringAsync ();

            var result = JsonSerializer.Deserialize<MovieServices>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            return result.Results;
        }
    }
}
