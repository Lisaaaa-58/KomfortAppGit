using System;
using System.Data.Common;

namespace Komfort.RawMaterial
{
    public class RawMaterialCalculator
    {
        public const int InvalidResult = -1;

        private readonly IMaterialCatalog catalog;

        public RawMaterialCalculator(IMaterialCatalog catalog)
        {
            this.catalog = catalog;
        }

        /// <summary>
        /// Количество сырья (целое, округление вверх) с учётом потерь.
        /// Возвращает -1, если типы не найдены или данные некорректны.
        /// </summary>
        public int CalculateRawMaterialAmount(
            int productTypeId,
            int materialTypeId,
            int productQuantity,
            double firstParam,
            double secondParam)
        {
            if (productQuantity <= 0)
            {
                return InvalidResult;
            }
            if (!IsPositiveNumber(firstParam) || !IsPositiveNumber(secondParam))
            {
                return InvalidResult;
            }

            double? productCoefficient;
            double? lossPercent;
            try
            {
                productCoefficient = catalog.GetProductTypeCoefficient(productTypeId);
                lossPercent = catalog.GetMaterialLossPercent(materialTypeId);
            }
            catch (DbException)
            {
                return InvalidResult;
            }

            if (productCoefficient == null || lossPercent == null)
            {
                return InvalidResult;
            }

            double amountPerUnit = firstParam * secondParam * productCoefficient.Value;
            double totalAmount = amountPerUnit * productQuantity * (1 + lossPercent.Value);
            // Round убирает «хвост» двоичной арифметики перед округлением вверх
            double roundedAmount = Math.Ceiling(Math.Round(totalAmount, 9));
            if (roundedAmount > int.MaxValue)
            {
                return InvalidResult;
            }
            return (int)roundedAmount;
        }

        private static bool IsPositiveNumber(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value) && value > 0;
        }
    }
}
