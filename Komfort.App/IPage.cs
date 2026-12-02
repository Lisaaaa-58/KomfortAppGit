namespace Komfort.App
{
    /// <summary>Контракт страницы для навигатора главного окна.</summary>
    public interface IPage
    {
        string PageTitle { get; }

        /// <summary>Можно ли покинуть страницу (например, нет несохранённых данных).</summary>
        bool CanLeave();

        /// <summary>Вызывается при возврате на страницу кнопкой «Назад».</summary>
        void OnReturned();
    }
}
