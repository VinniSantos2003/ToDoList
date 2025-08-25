using Classes.Contracts;

namespace Front.Services
{
    public class HtmlUserServices
    {
        private readonly HttpClient _httpClient;
        public HtmlUserServices(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        
        public async Task<HttpResponseMessage> PostUser(UserContract userContract)
        {
            return await _httpClient.PostAsJsonAsync("/User", userContract);
        }
    }
}
