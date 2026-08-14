using System.Text.Json;
using MiPrimerAPI.Models;

namespace MiPrimerAPI.Services
{
	public class ExternalApiService
	{
		private readonly HttpClient _httpClient;

		public ExternalApiService(HttpClient httpClient)
		{
			_httpClient = httpClient;
		}

		public async Task<List<User>> GetUsersAsync()
		{
			// 1. Hace la petición a la API externa
			var response = await _httpClient.GetAsync("https://reqres.in/api/users?page=1");
			response.EnsureSuccessStatusCode();

			// 2. Lee el texto JSON
			var content = await response.Content.ReadAsStringAsync();

			// 3. Lo convierte (deserializa) a nuestra clase C#
			var users = JsonSerializer.Deserialize<UserResponse>(content,
				new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

			return users?.Data ?? new List<User>();
		}
	}
}