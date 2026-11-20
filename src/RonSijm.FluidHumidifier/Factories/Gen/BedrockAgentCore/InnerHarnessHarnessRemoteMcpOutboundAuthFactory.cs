// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerHarnessHarnessRemoteMcpOutboundAuthFactory(Action<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth>
{

    internal InnerHarnessIamCredentialProviderFactory AwsIamFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth Create()
    {
        var harnessRemoteMcpOutboundAuthResult = CreateHarnessRemoteMcpOutboundAuth();
        factoryAction?.Invoke(harnessRemoteMcpOutboundAuthResult);

        return harnessRemoteMcpOutboundAuthResult;
    }

    private Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth CreateHarnessRemoteMcpOutboundAuth()
    {
        var harnessRemoteMcpOutboundAuthResult = new Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth();

        return harnessRemoteMcpOutboundAuthResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.HarnessTypes.HarnessRemoteMcpOutboundAuth result)
    {
        base.CreateChildren(result);

        result.AwsIam ??= AwsIamFactory?.Build();
    }

} // End Of Class

public static class InnerHarnessHarnessRemoteMcpOutboundAuthFactoryExtensions
{
    public static CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, InnerHarnessIamCredentialProviderFactory> WithAwsIam(this InnerHarnessHarnessRemoteMcpOutboundAuthFactory parentFactory, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null)
    {
        parentFactory.AwsIamFactory = new InnerHarnessIamCredentialProviderFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AwsIamFactory);
    }

    public static CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1>(this CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsIam(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsIam(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2>(this CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2, T3, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3>(this CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2, T3, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T3, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2, T3, T4, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3, T4>(this CombinedResult<InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2, T3, T4, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3, T4>(this CombinedResult<T1, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T3, T4, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T4, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory, InnerHarnessIamCredentialProviderFactory> WithAwsIam<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerHarnessHarnessRemoteMcpOutboundAuthFactory> combinedResult, Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsIam(combinedResult.T5, subFactoryAction).T2);
}
