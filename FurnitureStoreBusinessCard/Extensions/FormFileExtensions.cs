using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;

namespace FurnitureStoreBusinessCard.Extensions
{
    public static class FormFileExtensions
    {
        public static async Task<FileData?> ToFileDataAsync(this IFormFile? file)
        {
            if (file == null || file.Length == 0)
                return null;

            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream);

            return new FileData
            {
                Content = stream.ToArray(),
                Extension = Path.GetExtension(file.FileName)
            };
        }

        public static async Task<List<FileData>> ToFileDataListAsync(this IEnumerable<IFormFile>? files)
        {
            var result = new List<FileData>();

            if (files == null)
                return result;

            foreach (var file in files)
            {
                var fileData = await file.ToFileDataAsync();
                if (fileData != null)
                    result.Add(fileData);
            }

            return result;
        }

        public static FileData? FromBase64Image(string? base64Data, string? fallbackExtension = ".jpg")
        {
            if (string.IsNullOrWhiteSpace(base64Data))
                return null;

            try
            {
                var extension = fallbackExtension ?? ".jpg";
                var payload = base64Data;

                if (base64Data.Contains(','))
                {
                    var parts = base64Data.Split(',', 2);
                    payload = parts[1];

                    if (parts[0].Contains("png", StringComparison.OrdinalIgnoreCase))
                        extension = ".png";
                    else if (parts[0].Contains("webp", StringComparison.OrdinalIgnoreCase))
                        extension = ".webp";
                    else if (parts[0].Contains("jpeg", StringComparison.OrdinalIgnoreCase) ||
                             parts[0].Contains("jpg", StringComparison.OrdinalIgnoreCase))
                        extension = ".jpg";
                }

                if (!extension.StartsWith('.'))
                    extension = $".{extension}";

                return new FileData
                {
                    Content = Convert.FromBase64String(payload),
                    Extension = extension
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
