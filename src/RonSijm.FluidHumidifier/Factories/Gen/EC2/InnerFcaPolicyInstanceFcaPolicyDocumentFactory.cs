// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerFcaPolicyInstanceFcaPolicyDocumentFactory(Action<Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument> factoryAction = null) : SubResourceFactory<Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument>
{

    internal InnerFcaPolicyCidrRangeSpecificationsFactory CidrRangeSpecificationsFactory { get; set; }

    protected override Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument Create()
    {
        var instanceFcaPolicyDocumentResult = CreateInstanceFcaPolicyDocument();
        factoryAction?.Invoke(instanceFcaPolicyDocumentResult);

        return instanceFcaPolicyDocumentResult;
    }

    private Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument CreateInstanceFcaPolicyDocument()
    {
        var instanceFcaPolicyDocumentResult = new Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument();

        return instanceFcaPolicyDocumentResult;
    }
    public override void CreateChildren(Humidifier.EC2.FcaPolicyTypes.InstanceFcaPolicyDocument result)
    {
        base.CreateChildren(result);

        result.CidrRangeSpecifications ??= CidrRangeSpecificationsFactory?.Build();
    }

} // End Of Class

public static class InnerFcaPolicyInstanceFcaPolicyDocumentFactoryExtensions
{
    public static CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications(this InnerFcaPolicyInstanceFcaPolicyDocumentFactory parentFactory, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null)
    {
        parentFactory.CidrRangeSpecificationsFactory = new InnerFcaPolicyCidrRangeSpecificationsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CidrRangeSpecificationsFactory);
    }

    public static CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFcaPolicyInstanceFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFcaPolicyInstanceFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFcaPolicyInstanceFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T5, subFactoryAction).T2);
}
