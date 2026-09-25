namespace FurnitureStoreBusinessCard.Service.Interfaces
{
    /// <summary>
    /// Сервис работы с Email. Единственная задача - просто отправить сообщение
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Отправить email-письмо
        /// </summary>
        /// <param name="to">Кому</param>
        /// <param name="subject">Тема письма</param>
        /// <param name="body">HTML-содержимое письма</param>
        Task SendEmailAsync(string to, string subject, string body);
    }
}
