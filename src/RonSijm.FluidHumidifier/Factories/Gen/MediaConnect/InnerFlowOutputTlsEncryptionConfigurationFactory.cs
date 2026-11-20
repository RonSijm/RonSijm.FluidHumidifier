// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowOutputTlsEncryptionConfigurationFactory(Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration>
{

    protected override Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration Create()
    {
        var tlsEncryptionConfigurationResult = CreateTlsEncryptionConfiguration();
        factoryAction?.Invoke(tlsEncryptionConfigurationResult);

        return tlsEncryptionConfigurationResult;
    }

    private Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration CreateTlsEncryptionConfiguration()
    {
        var tlsEncryptionConfigurationResult = new Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration();

        return tlsEncryptionConfigurationResult;
    }

} // End Of Class

public static class InnerFlowOutputTlsEncryptionConfigurationFactoryExtensions
{
}
