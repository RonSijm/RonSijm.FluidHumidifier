// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class LayerFactory(string resourceName = null, Action<Humidifier.Lambda.Layer> factoryAction = null) : ResourceFactory<Humidifier.Lambda.Layer>(resourceName)
{

    protected override Humidifier.Lambda.Layer Create()
    {
        var layerResult = CreateLayer();
        factoryAction?.Invoke(layerResult);

        return layerResult;
    }

    private Humidifier.Lambda.Layer CreateLayer()
    {
        var layerResult = new Humidifier.Lambda.Layer
        {
            GivenName = InputResourceName,
        };

        return layerResult;
    }

} // End Of Class

public static class LayerFactoryExtensions
{
}
