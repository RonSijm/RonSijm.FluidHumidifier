// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowOutputRtmpPushSettingsFactory(Action<Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings>
{

    internal InnerFlowOutputTlsEncryptionFactory TlsEncryptionFactory { get; set; }

    protected override Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings Create()
    {
        var rtmpPushSettingsResult = CreateRtmpPushSettings();
        factoryAction?.Invoke(rtmpPushSettingsResult);

        return rtmpPushSettingsResult;
    }

    private Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings CreateRtmpPushSettings()
    {
        var rtmpPushSettingsResult = new Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings();

        return rtmpPushSettingsResult;
    }
    public override void CreateChildren(Humidifier.MediaConnect.FlowOutputTypes.RtmpPushSettings result)
    {
        base.CreateChildren(result);

        result.TlsEncryption ??= TlsEncryptionFactory?.Build();
    }

} // End Of Class

public static class InnerFlowOutputRtmpPushSettingsFactoryExtensions
{
    public static CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption(this InnerFlowOutputRtmpPushSettingsFactory parentFactory, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null)
    {
        parentFactory.TlsEncryptionFactory = new InnerFlowOutputTlsEncryptionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TlsEncryptionFactory);
    }

    public static CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1>(this CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithTlsEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1>(this CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithTlsEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2>(this CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2>(this CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2>(this CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2, T3, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3>(this CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2, T3, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3>(this CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory, T3, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3>(this CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory, T3> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowOutputRtmpPushSettingsFactory, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFlowOutputRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2, T3, T4, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3, T4>(this CombinedResult<InnerFlowOutputRtmpPushSettingsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2, T3, T4, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3, T4>(this CombinedResult<T1, InnerFlowOutputRtmpPushSettingsFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory, T3, T4, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFlowOutputRtmpPushSettingsFactory, T3, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFlowOutputRtmpPushSettingsFactory, T4, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFlowOutputRtmpPushSettingsFactory, T4> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFlowOutputRtmpPushSettingsFactory, InnerFlowOutputTlsEncryptionFactory> WithTlsEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFlowOutputRtmpPushSettingsFactory> combinedResult, Action<Humidifier.MediaConnect.FlowOutputTypes.TlsEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTlsEncryption(combinedResult.T5, subFactoryAction).T2);
}
