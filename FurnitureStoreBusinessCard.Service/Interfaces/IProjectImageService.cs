using FurnitureStoreBusinessCard.Domain.DTO.Request.Image;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис управления изображениями в галерее проектов
    /// Отвечает за добавление, удаление и изменение порядка изображений
    /// </summary>
    public interface IProjectImageService
    {
        /// <summary>
        /// Добавить одно или несколько изображений в галерею проекта
        /// Изображения сохраняются на диск, в БД записываются пути
        /// Новые изображения добавляются в конец галереи
        /// </summary>
        /// <param name="request">Id проекта и список изображений в виде FileData</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> AddImagesAsync(AddProjectImagesRequest request);

        /// <summary>
        /// Удалить изображение из галереи по его идентификатору
        /// Файл удаляется с диска, запись — из БД
        /// </summary>
        /// <param name="imageId">Идентификатор изображения</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> DeleteImageAsync(int imageId);

        /// <summary>
        /// Изменить порядок отображения изображений в галерее проекта
        /// </summary>
        /// <param name="request">Список пар {ImageId, ReorderNumber}</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> ReorderImagesAsync(ReorderProjectImagesListRequest request);
    }
}
