# Komfort — метод расчёта сырья
Репозиторий должен называться так же, как проект.

`RawMaterialCalculator.CalculateRawMaterialAmount(productTypeId, materialTypeId, productQuantity, firstParam, secondParam)`
возвращает целое количество сырья (округление вверх) или -1 при неверных данных.
Формула: `firstParam * secondParam * коэффициент_типа_продукции * количество * (1 + процент_потерь)`.
Данные берутся через `IMaterialCatalog` (реализация для SQLite: `SqliteMaterialCatalog`).
