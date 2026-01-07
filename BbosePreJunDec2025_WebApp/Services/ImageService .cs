using BbosePreJunDec2025_WebApp.ServiceContracts;

namespace BbosePreJunDec2025_WebApp.Services
{
    public class ImageService:IImageService
    {
        private readonly HttpClient _httpClient;

        public ImageService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<string> GetBase64ImageFromUrlAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl))
                return null;

            try
            {
                var imageBytes = await _httpClient.GetByteArrayAsync(imageUrl);
                return $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}";
            }
            catch
            {
                // Optionally log the error
                return null;
            }
        }

        public async Task<(string photoBase64, string signatureBase64)> GetPhotoAndSignatureAsync(string photoUrl, string signatureUrl)
        {
            var photoBase64 = await GetBase64ImageFromUrlAsync(photoUrl);
            var signatureBase64 = await GetBase64ImageFromUrlAsync(signatureUrl);
            return (photoBase64, signatureBase64);
        }
    }
}
