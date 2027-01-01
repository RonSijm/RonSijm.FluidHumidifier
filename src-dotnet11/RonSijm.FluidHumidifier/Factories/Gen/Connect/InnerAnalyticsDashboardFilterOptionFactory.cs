// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardFilterOptionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.FilterOption>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.FilterOption Create()
    {
        var filterOptionResult = CreateFilterOption();
        factoryAction?.Invoke(filterOptionResult);

        return filterOptionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.FilterOption CreateFilterOption()
    {
        var filterOptionResult = new Humidifier.Connect.AnalyticsDashboardTypes.FilterOption();

        return filterOptionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardFilterOptionFactoryExtensions
{
}
