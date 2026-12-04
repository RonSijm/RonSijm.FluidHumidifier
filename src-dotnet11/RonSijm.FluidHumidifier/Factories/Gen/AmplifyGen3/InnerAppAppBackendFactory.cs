// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAppBackendFactory(Action<Humidifier.AmplifyGen3.AppTypes.AppBackend> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AppBackend>
{

    protected override Humidifier.AmplifyGen3.AppTypes.AppBackend Create()
    {
        var appBackendResult = CreateAppBackend();
        factoryAction?.Invoke(appBackendResult);

        return appBackendResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AppBackend CreateAppBackend()
    {
        var appBackendResult = new Humidifier.AmplifyGen3.AppTypes.AppBackend();

        return appBackendResult;
    }

} // End Of Class

public static class InnerAppAppBackendFactoryExtensions
{
}
