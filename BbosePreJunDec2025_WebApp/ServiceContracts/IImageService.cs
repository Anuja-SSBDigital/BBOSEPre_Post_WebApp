namespace BbosePreJunDec2025_WebApp.ServiceContracts
{
    public interface IImageService
    {
        Task<string> GetBase64ImageFromUrlAsync(string imageUrl);
        Task<(string photoBase64, string signatureBase64)> GetPhotoAndSignatureAsync(string photoUrl, string signatureUrl);

}
}
