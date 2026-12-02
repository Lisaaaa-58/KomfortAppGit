namespace Komfort.RawMaterial
{
    /// <summary>Источник коэффициентов типов продукции и процентов потерь материалов.</summary>
    public interface IMaterialCatalog
    {
        /// <summary>Коэффициент типа продукции или null, если тип не найден.</summary>
        double? GetProductTypeCoefficient(int productTypeId);

        /// <summary>Процент потерь материала или null, если тип не найден.</summary>
        double? GetMaterialLossPercent(int materialTypeId);
    }
}
