namespace FurnitureStoreBusinessCard.Domain.DTO.Request.Image
{
    /// <summary>
    /// Представление загруженного файла
    /// </summary>
    public class FileData
    {
        /// <summary>
        /// Содержимое файла в виде массива байт
        /// </summary>
        public byte[] Content { get; set; } = Array.Empty<byte>();

        /// <summary>
        /// Расширение файла (например: ".jpg", ".png")
        /// </summary>
        public string Extension { get; set; } = string.Empty;
    }
}
