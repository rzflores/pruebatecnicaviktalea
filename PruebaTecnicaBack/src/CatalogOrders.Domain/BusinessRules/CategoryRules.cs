namespace CatalogOrders.Domain.BusinessRules;

using CatalogOrders.Domain.Common;

public static class CategoryRules
{
    public static Result CanDeactivate(bool hasActiveProducts)
    {
        if (hasActiveProducts)
            return Result.Failure(
                "No se puede desactivar una categoría que tiene productos activos.");

        return Result.Success();
    }
}