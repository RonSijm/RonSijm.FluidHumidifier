// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowOutputTlsEncryptionFactory(Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption>
{

    internal InnerFlowOutputTlsEncryptionConfigurationFactory EncryptionConfigurationFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption Create()
    {
        var tlsEncryptionResult = CreateTlsEncryption();
        factoryAction?.Invoke(tlsEncryptionResult);

        return tlsEncryptionResult;
    }

    private Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption CreateTlsEncryption()
    {
        var tlsEncryptionResult = new Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption();

        return tlsEncryptionResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption result)
    {
        base.CreateChildren(result);

        result.EncryptionConfiguration ??= EncryptionConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerFlowOutputTlsEncryptionFactoryExtensions
{
    public static CombinedResult<InnerFlowOutputTlsEncryptionFactory, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration(this InnerFlowOutputTlsEncryptionFactory parentFactory, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null)
    {
        parentFactory.EncryptionConfigurationFactory = new InnerFlowOutputTlsEncryptionConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EncryptionConfigurationFactory);
    }

    public static CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1>(this CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1>(this CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2, T3, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2, T3, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory, T3, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowOutputTlsEncryptionFactory, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowOutputTlsEncryptionFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2, T3, T4, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerFlowOutputTlsEncryptionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2, T3, T4, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowOutputTlsEncryptionFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory, T3, T4, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowOutputTlsEncryptionFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowOutputTlsEncryptionFactory, T4, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowOutputTlsEncryptionFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowOutputTlsEncryptionFactory, InnerFlowOutputTlsEncryptionConfigurationFactory> WithEncryptionConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowOutputTlsEncryptionFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryptionConfiguration(combinedResult.T5, subFactoryAction).T2);
}
