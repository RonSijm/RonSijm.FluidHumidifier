// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerFcaPolicyNatFcaPolicyDocumentFactory(Action<Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument> factoryAction = null) : SubResourceFactory<Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument>
{

    internal InnerFcaPolicyCidrRangeSpecificationsFactory CidrRangeSpecificationsFactory { get; set; }

    protected override Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument Create()
    {
        var natFcaPolicyDocumentResult = CreateNatFcaPolicyDocument();
        factoryAction?.Invoke(natFcaPolicyDocumentResult);

        return natFcaPolicyDocumentResult;
    }

    private Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument CreateNatFcaPolicyDocument()
    {
        var natFcaPolicyDocumentResult = new Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument();

        return natFcaPolicyDocumentResult;
    }
    public override void CreateChildren(Humidifier.EC2.FcaPolicyTypes.NatFcaPolicyDocument result)
    {
        base.CreateChildren(result);

        result.CidrRangeSpecifications ??= CidrRangeSpecificationsFactory?.Build();
    }

} // End Of Class

public static class InnerFcaPolicyNatFcaPolicyDocumentFactoryExtensions
{
    public static CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications(this InnerFcaPolicyNatFcaPolicyDocumentFactory parentFactory, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null)
    {
        parentFactory.CidrRangeSpecificationsFactory = new InnerFcaPolicyCidrRangeSpecificationsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CidrRangeSpecificationsFactory);
    }

    public static CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyNatFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFcaPolicyNatFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<InnerFcaPolicyNatFcaPolicyDocumentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, InnerFcaPolicyNatFcaPolicyDocumentFactory, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFcaPolicyNatFcaPolicyDocumentFactory, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyNatFcaPolicyDocumentFactory, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFcaPolicyNatFcaPolicyDocumentFactory, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFcaPolicyNatFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFcaPolicyNatFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T5, subFactoryAction).T2);
}
