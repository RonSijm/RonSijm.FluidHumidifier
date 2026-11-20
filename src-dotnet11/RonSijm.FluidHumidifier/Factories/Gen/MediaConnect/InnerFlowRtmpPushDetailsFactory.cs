// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaConnect;

public class InnerFlowRtmpPushDetailsFactory(Action<Humidifier.MediaConnect.FlowTypes.RtmpPushDetails> factoryAction = null) : SubResourceFactory<Humidifier.MediaConnect.FlowTypes.RtmpPushDetails>
{

    protected override Humidifier.MediaConnect.FlowTypes.RtmpPushDetails Create()
    {
        var rtmpPushDetailsResult = CreateRtmpPushDetails();
        factoryAction?.Invoke(rtmpPushDetailsResult);

        return rtmpPushDetailsResult;
    }

    private Humidifier.MediaConnect.FlowTypes.RtmpPushDetails CreateRtmpPushDetails()
    {
        var rtmpPushDetailsResult = new Humidifier.MediaConnect.FlowTypes.RtmpPushDetails();

        return rtmpPushDetailsResult;
    }

} // End Of Class

public static class InnerFlowRtmpPushDetailsFactoryExtensions
{
}
