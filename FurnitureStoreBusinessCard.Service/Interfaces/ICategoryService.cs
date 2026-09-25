using FurnitureStoreBusinessCard.Domain.DTO.Request.Category;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Category;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис управления категориями проектов.
    /// Используется в админ-панели
    /// </summary>
    public interface ICategoryService
    {
        /// <summary>
        /// Получить все категории с количеством проектов в каждой (для админ-панели)
        /// </summary>
        /// <returns>Список категорий, отсортированный по DisplayOrder</returns>
        Task<BaseResponse<IEnumerable<CategoryResponse>>> GetAllCategoriesAsync();

        /// <summary>
        /// Получить категорию по идентификатору
        /// </summary>
        /// <param name="categoryId">Идентификатор категории</param>
        /// <returns>Категория</returns>
        Task<BaseResponse<CategoryResponse>> GetCategoryByIdAsync(int categoryId);

        /// <summary>
        /// Создать новую категорию
        /// </summary>
        /// <param name="request">Название новой категории</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> CreateCategoryAsync(CreateCategoryRequest request);

        /// <summary>
        /// Обновить существующую категорию
        /// </summary>
        /// <param name="request">Id категории и новое название</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> UpdateCategoryAsync(UpdateCategoryRequest request);

        /// <summary>
        /// Удалить категорию по идентификатору
        /// Вместе с категорией каскадно удаляются все проекты внутри неё
        /// </summary>
        /// <param name="categoryId">Идентификатор категории</param>
        /// <returns>
        /// NoContent — категория успешно удалена.
        /// NotFound — категория не найдена.
        /// </returns>
        Task<BaseResponse<bool>> DeleteCategoryAsync(int categoryId);

        /// <summary>
        /// Изменить порядок отображения категорий
        /// </summary>
        /// <param name="request">Список пар {CategoryId, ReorderNumber}</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - что-то пошло не так)</returns>
        Task<BaseResponse<bool>> ReorderCategoriesAsync(ReorderCategoriesListRequest request);
    }
}
