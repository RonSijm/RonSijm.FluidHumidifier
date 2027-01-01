// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorAzureInfrastructureFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure>
{

    internal InnerConnectorAzureFlowLogsInfrastructureFactory FlowLogsFactory { get; set; }

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure Create()
    {
        var azureInfrastructureResult = CreateAzureInfrastructure();
        factoryAction?.Invoke(azureInfrastructureResult);

        return azureInfrastructureResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure CreateAzureInfrastructure()
    {
        var azureInfrastructureResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure();

        return azureInfrastructureResult;
    }
    public override void CreateChildren(Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure result)
    {
        base.CreateChildren(result);

        result.FlowLogs ??= FlowLogsFactory?.Build();
    }

} // End Of Class

public static class InnerConnectorAzureInfrastructureFactoryExtensions
{
    public static CombinedResult<InnerConnectorAzureInfrastructureFactory, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs(this InnerConnectorAzureInfrastructureFactory parentFactory, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null)
    {
        parentFactory.FlowLogsFactory = new InnerConnectorAzureFlowLogsInfrastructureFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.FlowLogsFactory);
    }

    public static CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1>(this CombinedResult<InnerConnectorAzureInfrastructureFactory, T1> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, WithFlowLogs(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1>(this CombinedResult<T1, InnerConnectorAzureInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, WithFlowLogs(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2>(this CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2>(this CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2>(this CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2, T3, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3>(this CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2, T3, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3>(this CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory, T3, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3>(this CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorAzureInfrastructureFactory, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConnectorAzureInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2, T3, T4, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3, T4>(this CombinedResult<InnerConnectorAzureInfrastructureFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2, T3, T4, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3, T4>(this CombinedResult<T1, InnerConnectorAzureInfrastructureFactory, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory, T3, T4, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConnectorAzureInfrastructureFactory, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorAzureInfrastructureFactory, T4, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConnectorAzureInfrastructureFactory, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConnectorAzureInfrastructureFactory, InnerConnectorAzureFlowLogsInfrastructureFactory> WithFlowLogs<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConnectorAzureInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureFlowLogsInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFlowLogs(combinedResult.T5, subFactoryAction).T2);
}
