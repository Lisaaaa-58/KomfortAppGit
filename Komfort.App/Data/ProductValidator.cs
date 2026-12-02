using System.Globalization;

namespace Komfort.App.Data
{
    /// <summary>Проверка полей формы продукции. При ошибке возвращает false и текст ошибки.</summary>
    public static class ProductValidator
    {
        private const int MaxArticleLength = 10;
        private const int MaxNameLength = 200;
        private const decimal MaxPrice = 9999999999.99m;

        public static bool TryParseArticle(string text, out long article, out string error)
        {
            article = 0;
            text = (text ?? string.Empty).Trim();
            if (text.Length == 0)
            {
                error = "Артикул не заполнен. Введите артикул — целое число, например 1549922.";
                return false;
            }
            foreach (char symbol in text)
            {
                if (symbol < '0' || symbol > '9')
                {
                    error = "Артикул должен состоять только из цифр. Уберите буквы, пробелы и знаки.";
                    return false;
                }
            }
            if (text.Length > MaxArticleLength)
            {
                error = $"Артикул слишком длинный (не более {MaxArticleLength} цифр).";
                return false;
            }
            article = long.Parse(text, CultureInfo.InvariantCulture);
            error = null;
            return true;
        }

        public static bool TryParseName(string text, out string name, out string error)
        {
            name = string.Join(
                " ",
                (text ?? string.Empty).Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries));
            if (name.Length == 0)
            {
                error = "Наименование не заполнено. Введите название продукции.";
                return false;
            }
            if (name.Length > MaxNameLength)
            {
                error = $"Наименование слишком длинное (не более {MaxNameLength} символов).";
                return false;
            }
            error = null;
            return true;
        }

        public static bool TryParsePrice(string text, out decimal price, out string error)
        {
            price = 0;
            text = (text ?? string.Empty).Replace(" ", string.Empty).Replace("\u00A0", string.Empty)
                .Replace(',', '.');
            if (text.Length == 0)
            {
                error = "Минимальная стоимость не заполнена. Введите число, например 12350.50.";
                return false;
            }
            const NumberStyles styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
            if (!decimal.TryParse(text, styles, CultureInfo.InvariantCulture, out decimal parsed))
            {
                error = "Стоимость должна быть числом, например 12350.50. Уберите лишние символы.";
                return false;
            }
            if (parsed < 0)
            {
                error = "Стоимость не может быть отрицательной. Введите значение 0 или больше.";
                return false;
            }
            if (decimal.Round(parsed, 2) != parsed)
            {
                error = "Стоимость указывается с точностью до сотых (не более двух знаков после запятой).";
                return false;
            }
            if (parsed > MaxPrice)
            {
                error = "Стоимость слишком велика. Проверьте введённое значение.";
                return false;
            }
            price = decimal.Round(parsed, 2);
            error = null;
            return true;
        }
    }
}
