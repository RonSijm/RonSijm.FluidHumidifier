// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerHarnessHarnessRemoteMcpConfigFactory(Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig>
{

    internal InnerHarnessHarnessRemoteMcpOutboundAuthFactory OutboundAuthFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig Create()
    {
        var harnessRemoteMcpConfigResult = CreateHarnessRemoteMcpConfig();
        factoryAction?.Invoke(harnessRemoteMcpConfigResult);

        return harnessRemoteMcpConfigResult;
    }

    private Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig CreateHarnessRemoteMcpConfig()
    {
        var harnessRemoteMcpConfigResult = new Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig();

        return harnessRemoteMcpConfigResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpConfig result)
    {
        base.CreateChildren(result);

        result.OutboundAuth ??= OutboundAuthFactory?.Build();
    }

} // End Of Class

public static class InnerHarnessHarnessRemoteMcpConfigFactoryExtensions
{
    public static CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth(this InnerHarnessHarnessRemoteMcpConfigFactory parentFactory, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null)
    {
        parentFactory.OutboundAuthFactory = new InnerHarnessHarnessRemoteMcpOutboundAuthFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OutboundAuthFactory);
    }

    public static CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1>(this CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutboundAuth(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, WithOutboundAuth(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2>(this CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3>(this CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpConfigFactory, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpConfigFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2, T3, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3, T4>(this CombinedResult<InnerHarnessHarnessRemoteMcpConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2, T3, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3, T4>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory, T3, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpConfigFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpConfigFactory, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpConfigFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerHarnessHarnessRemoteMcpConfigFactory, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> WithOutboundAuth<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerHarnessHarnessRemoteMcpConfigFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOutboundAuth(combinedResult.T5, subFactoryAction).T2);
}
