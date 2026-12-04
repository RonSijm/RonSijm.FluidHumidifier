// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerSubscriberMskParametersFactory(Action<Humidifier.EventsV2.SubscriberTypes.MskParameters> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.SubscriberTypes.MskParameters>
{

    protected override Humidifier.EventsV2.SubscriberTypes.MskParameters Create()
    {
        var mskParametersResult = CreateMskParameters();
        factoryAction?.Invoke(mskParametersResult);

        return mskParametersResult;
    }

    private Humidifier.EventsV2.SubscriberTypes.MskParameters CreateMskParameters()
    {
        var mskParametersResult = new Humidifier.EventsV2.SubscriberTypes.MskParameters();

        return mskParametersResult;
    }

} // End Of Class

public static class InnerSubscriberMskParametersFactoryExtensions
{
}
