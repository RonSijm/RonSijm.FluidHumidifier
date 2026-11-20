// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerFcaPolicyPcxFcaPolicyDocumentFactory(Action<Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument> factoryAction = null) : SubResourceFactory<Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument>
{

    internal InnerFcaPolicyCidrRangeSpecificationsFactory CidrRangeSpecificationsFactory { get; set; }

    protected override Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument Create()
    {
        var pcxFcaPolicyDocumentResult = CreatePcxFcaPolicyDocument();
        factoryAction?.Invoke(pcxFcaPolicyDocumentResult);

        return pcxFcaPolicyDocumentResult;
    }

    private Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument CreatePcxFcaPolicyDocument()
    {
        var pcxFcaPolicyDocumentResult = new Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument();

        return pcxFcaPolicyDocumentResult;
    }
    public override void CreateChildren(Humidifier.EC2.FcaPolicyTypes.PcxFcaPolicyDocument result)
    {
        base.CreateChildren(result);

        result.CidrRangeSpecifications ??= CidrRangeSpecificationsFactory?.Build();
    }

} // End Of Class

public static class InnerFcaPolicyPcxFcaPolicyDocumentFactoryExtensions
{
    public static CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications(this InnerFcaPolicyPcxFcaPolicyDocumentFactory parentFactory, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null)
    {
        parentFactory.CidrRangeSpecificationsFactory = new InnerFcaPolicyCidrRangeSpecificationsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CidrRangeSpecificationsFactory);
    }

    public static CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1>(this CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2>(this CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T3, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T3> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyPcxFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFcaPolicyPcxFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<InnerFcaPolicyPcxFcaPolicyDocumentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T2, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T3, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T3, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T4, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFcaPolicyPcxFcaPolicyDocumentFactory, T4> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFcaPolicyPcxFcaPolicyDocumentFactory, InnerFcaPolicyCidrRangeSpecificationsFactory> WithCidrRangeSpecifications<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFcaPolicyPcxFcaPolicyDocumentFactory> combinedResult, Action<Humidifier.EC2.FcaPolicyTypes.CidrRangeSpecifications> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCidrRangeSpecifications(combinedResult.T5, subFactoryAction).T2);
}
