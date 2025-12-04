using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace SecondHandTrade.Services
{
    public interface IImageService
    {
        Task<string> SaveImageAsync(IFormFile imageFile);
        void DeleteImage(string imagePath);
    }
}