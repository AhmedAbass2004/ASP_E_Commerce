using AutoMapper;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Domain.Enities;
using Microsoft.Extensions.Options;

namespace E_Commerce.Application.Profiles
{
    internal class ProductPictureUrlResolver : IValueResolver<Product, ProductDTO, string>
    {
        private readonly UrlSettings _urlSettings;

        public ProductPictureUrlResolver(IOptions<UrlSettings> options)
        {
            _urlSettings = options.Value;
        }

        public string Resolve(
            Product source,
            ProductDTO destination,
            string destMember,
            ResolutionContext context
        )
        {
            var pictureUrl = source.PictureUrl.TrimEnd('/');
            var baseUrl = _urlSettings.BaseUrl.TrimStart('/');
            return $"{baseUrl}/Files/{pictureUrl}";
        }
    }

    public class UrlSettings
    {
        public string BaseUrl { get; set; } = default!;
    }
}
