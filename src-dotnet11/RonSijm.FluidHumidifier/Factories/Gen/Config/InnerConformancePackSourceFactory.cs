// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Config;

public class InnerConformancePackSourceFactory(Action<Humidifier.Config.ConformancePackTypes.Source> factoryAction = null) : SubResourceFactory<Humidifier.Config.ConformancePackTypes.Source>
{

    protected override Humidifier.Config.ConformancePackTypes.Source Create()
    {
        var sourceResult = CreateSource();
        factoryAction?.Invoke(sourceResult);

        return sourceResult;
    }

    private Humidifier.Config.ConformancePackTypes.Source CreateSource()
    {
        var sourceResult = new Humidifier.Config.ConformancePackTypes.Source();

        return sourceResult;
    }

} // End Of Class

public static class InnerConformancePackSourceFactoryExtensions
{
}
