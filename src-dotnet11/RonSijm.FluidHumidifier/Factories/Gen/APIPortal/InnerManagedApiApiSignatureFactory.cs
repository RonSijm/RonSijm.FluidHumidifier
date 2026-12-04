// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerManagedApiApiSignatureFactory(Action<Humidifier.APIPortal.ManagedApiTypes.ApiSignature> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ManagedApiTypes.ApiSignature>
{

    protected override Humidifier.APIPortal.ManagedApiTypes.ApiSignature Create()
    {
        var apiSignatureResult = CreateApiSignature();
        factoryAction?.Invoke(apiSignatureResult);

        return apiSignatureResult;
    }

    private Humidifier.APIPortal.ManagedApiTypes.ApiSignature CreateApiSignature()
    {
        var apiSignatureResult = new Humidifier.APIPortal.ManagedApiTypes.ApiSignature();

        return apiSignatureResult;
    }

} // End Of Class

public static class InnerManagedApiApiSignatureFactoryExtensions
{
}
