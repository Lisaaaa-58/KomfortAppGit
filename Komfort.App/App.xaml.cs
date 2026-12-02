using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace Komfort.App
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Русская культура для форматирования чисел (запятая, разделитель групп)
            var russianCulture = new CultureInfo("ru-RU");
            CultureInfo.DefaultThreadCurrentCulture = russianCulture;
            CultureInfo.DefaultThreadCurrentUICulture = russianCulture;
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(russianCulture.IetfLanguageTag)));
            base.OnStartup(e);
        }
    }
}
