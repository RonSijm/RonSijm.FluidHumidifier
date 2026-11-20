// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class TransitGatewayPeeringAttachmentFactory(string resourceName = null, Action<Humidifier.EC2.TransitGatewayPeeringAttachment> factoryAction = null) : ResourceFactory<Humidifier.EC2.TransitGatewayPeeringAttachment>(resourceName)
{

    internal InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory OptionsFactory { get; set; }

    protected override Humidifier.EC2.TransitGatewayPeeringAttachment Create()
    {
        var transitGatewayPeeringAttachmentResult = CreateTransitGatewayPeeringAttachment();
        factoryAction?.Invoke(transitGatewayPeeringAttachmentResult);

        return transitGatewayPeeringAttachmentResult;
    }

    private Humidifier.EC2.TransitGatewayPeeringAttachment CreateTransitGatewayPeeringAttachment()
    {
        var transitGatewayPeeringAttachmentResult = new Humidifier.EC2.TransitGatewayPeeringAttachment
        {
            GivenName = InputResourceName,
        };

        return transitGatewayPeeringAttachmentResult;
    }
    public override void CreateChildren(Humidifier.EC2.TransitGatewayPeeringAttachment result)
    {
        base.CreateChildren(result);

        result.Options ??= OptionsFactory?.Build();
    }

} // End Of Class

public static class TransitGatewayPeeringAttachmentFactoryExtensions
{
    public static CombinedResult<TransitGatewayPeeringAttachmentFactory, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions(this TransitGatewayPeeringAttachmentFactory parentFactory, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null)
    {
        parentFactory.OptionsFactory = new InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OptionsFactory);
    }

    public static CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1>(this CombinedResult<TransitGatewayPeeringAttachmentFactory, T1> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1>(this CombinedResult<T1, TransitGatewayPeeringAttachmentFactory> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2>(this CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2>(this CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2>(this CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2, T3, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3>(this CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2, T3, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3>(this CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2, T3> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory, T3, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3>(this CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory, T3> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, TransitGatewayPeeringAttachmentFactory, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3>(this CombinedResult<T1, T2, T3, TransitGatewayPeeringAttachmentFactory> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2, T3, T4, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3, T4>(this CombinedResult<TransitGatewayPeeringAttachmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2, T3, T4, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3, T4>(this CombinedResult<T1, TransitGatewayPeeringAttachmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory, T3, T4, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, TransitGatewayPeeringAttachmentFactory, T3, T4> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, TransitGatewayPeeringAttachmentFactory, T4, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, TransitGatewayPeeringAttachmentFactory, T4> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, TransitGatewayPeeringAttachmentFactory, InnerTransitGatewayPeeringAttachmentTransitGatewayPeeringAttachmentOptionsFactory> WithOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, TransitGatewayPeeringAttachmentFactory> combinedResult, Action<Humidifier.EC2.TransitGatewayPeeringAttachmentTypes.TransitGatewayPeeringAttachmentOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOptions(combinedResult.T5, subFactoryAction).T2);
}
