using FurnitureStoreBusinessCard.Domain.DTO.Request.Project;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Category;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Portfolio;
using FurnitureStoreBusinessCard.Domain.DTO.Response.Project;
using FurnitureStoreBusinessCard.Domain.ResponseModel;

namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис управления проектами.
    /// Используется в админ-панели и на публичной детальной странице проекта.
    /// </summary>
    public interface IProjectService
    {
        #region Публичная часть (Portfolio)

        /// <summary>
        /// Получить все категории с проектами для главной страницы портфолио
        /// Категории и проекты внутри отсортированы по DisplayOrder
        /// </summary>
        /// <returns>Все категории с проектами</returns>
        Task<BaseResponse<IEnumerable<CategoryWithProjectsResponse>>> GetPortfolioAsync();

        /// <summary>
        /// Получить детальную информацию о проекте с галереей изображений
        /// </summary>
        /// <param name="projectId">Идентификатор проекта</param>
        /// <returns>Детальная информация о проекте</returns>
        Task<BaseResponse<ProjectDetailResponse>> GetProjectDetailsAsync(int projectId);

        #endregion

        #region Администраторская часть (Project)

        /// <summary>
        /// Получить все проекты, сгруппированные по категориям (для админ-панели).
        /// Категории и проекты внутри отсортированы по DisplayOrder.
        /// </summary>
        /// <returns>Категории со списком проектов внутри них</returns>
        Task<BaseResponse<IEnumerable<CategoryWithProjectsAdminResponse>>> GetAllProjectsAsync();

        /// <summary>
        /// Получить проект по идентификатору с полной информацией для админ-панели
        /// </summary>
        /// <param name="projectId">Идентификатор проекта</param>
        /// <returns>Проект с категорией</returns>
        Task<BaseResponse<ProjectAdminResponse>> GetProjectByIdAsync(int projectId);

        /// <summary>
        /// Создать новый проект с главным изображением
        /// Главное изображение сохраняется на диск, в БД записывается путь
        /// </summary>
        /// <param name="request">Данные проекта, включая главное изображение в виде FileData</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> CreateProjectAsync(CreateProjectRequest request);

        /// <summary>
        /// Обновить существующий проект
        /// Если передан новый MainImage, старое изображение удаляется с диска и заменяется новым (но в галерее остается)
        /// </summary>
        /// <param name="request">Новые данные проекта (MainImage опционально)</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> UpdateProjectAsync(UpdateProjectRequest request);

        /// <summary>
        /// Удалить проект вместе с главным изображением и всеми изображениями галереи с диска
        /// </summary>
        /// <param name="projectId">Идентификатор проекта</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> DeleteProjectAsync(int projectId);

        /// <summary>
        /// Изменить порядок отображения проектов
        /// </summary>
        /// <param name="request">Список пар {ProjectId, ReorderNumber}</param>
        /// <returns>Флаг успешности операции (true - операция успешна, false - нет)</returns>
        Task<BaseResponse<bool>> ReorderProjectsAsync(ReorderProjectsListRequest request);

        #endregion
    }
}
