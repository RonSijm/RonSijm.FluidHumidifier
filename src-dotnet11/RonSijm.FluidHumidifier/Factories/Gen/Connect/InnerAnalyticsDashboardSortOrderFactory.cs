// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardSortOrderFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.SortOrder> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.SortOrder>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.SortOrder Create()
    {
        var sortOrderResult = CreateSortOrder();
        factoryAction?.Invoke(sortOrderResult);

        return sortOrderResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.SortOrder CreateSortOrder()
    {
        var sortOrderResult = new Humidifier.Connect.AnalyticsDashboardTypes.SortOrder();

        return sortOrderResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardSortOrderFactoryExtensions
{
}
