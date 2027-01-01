// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetSortOrderFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.SortOrder Create()
    {
        var sortOrderResult = CreateSortOrder();
        factoryAction?.Invoke(sortOrderResult);

        return sortOrderResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.SortOrder CreateSortOrder()
    {
        var sortOrderResult = new Humidifier.Connect.AnalyticsWidgetTypes.SortOrder();

        return sortOrderResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetSortOrderFactoryExtensions
{
}
