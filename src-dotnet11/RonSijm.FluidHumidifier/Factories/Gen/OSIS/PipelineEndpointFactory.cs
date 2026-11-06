// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.OSIS;

public class PipelineEndpointFactory(string resourceName = null, Action<Humidifier.OSIS.PipelineEndpoint> factoryAction = null) : ResourceFactory<Humidifier.OSIS.PipelineEndpoint>(resourceName)
{

    internal InnerPipelineEndpointVpcOptionsFactory VpcOptionsFactory { get; set; }

    protected override Humidifier.OSIS.PipelineEndpoint Create()
    {
        var pipelineEndpointResult = CreatePipelineEndpoint();
        factoryAction?.Invoke(pipelineEndpointResult);

        return pipelineEndpointResult;
    }

    private Humidifier.OSIS.PipelineEndpoint CreatePipelineEndpoint()
    {
        var pipelineEndpointResult = new Humidifier.OSIS.PipelineEndpoint
        {
            GivenName = InputResourceName,
        };

        return pipelineEndpointResult;
    }
    public override void CreateChildren(Humidifier.OSIS.PipelineEndpoint result)
    {
        base.CreateChildren(result);

        result.VpcOptions ??= VpcOptionsFactory?.Build();
    }

} // End Of Class

public static class PipelineEndpointFactoryExtensions
{
    public static CombinedResult<PipelineEndpointFactory, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions(this PipelineEndpointFactory parentFactory, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null)
    {
        parentFactory.VpcOptionsFactory = new InnerPipelineEndpointVpcOptionsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.VpcOptionsFactory);
    }

    public static CombinedResult<PipelineEndpointFactory, T1, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1>(this CombinedResult<PipelineEndpointFactory, T1> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithVpcOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PipelineEndpointFactory, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1>(this CombinedResult<T1, PipelineEndpointFactory> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithVpcOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PipelineEndpointFactory, T1, T2, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2>(this CombinedResult<PipelineEndpointFactory, T1, T2> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PipelineEndpointFactory, T2, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2>(this CombinedResult<T1, PipelineEndpointFactory, T2> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PipelineEndpointFactory, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2>(this CombinedResult<T1, T2, PipelineEndpointFactory> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PipelineEndpointFactory, T1, T2, T3, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3>(this CombinedResult<PipelineEndpointFactory, T1, T2, T3> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PipelineEndpointFactory, T2, T3, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3>(this CombinedResult<T1, PipelineEndpointFactory, T2, T3> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PipelineEndpointFactory, T3, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3>(this CombinedResult<T1, T2, PipelineEndpointFactory, T3> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PipelineEndpointFactory, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3>(this CombinedResult<T1, T2, T3, PipelineEndpointFactory> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PipelineEndpointFactory, T1, T2, T3, T4, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3, T4>(this CombinedResult<PipelineEndpointFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PipelineEndpointFactory, T2, T3, T4, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3, T4>(this CombinedResult<T1, PipelineEndpointFactory, T2, T3, T4> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PipelineEndpointFactory, T3, T4, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, PipelineEndpointFactory, T3, T4> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PipelineEndpointFactory, T4, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PipelineEndpointFactory, T4> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PipelineEndpointFactory, InnerPipelineEndpointVpcOptionsFactory> WithVpcOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PipelineEndpointFactory> combinedResult, Action<Humidifier.OSIS.PipelineEndpointTypes.VpcOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithVpcOptions(combinedResult.T5, subFactoryAction).T2);
}
