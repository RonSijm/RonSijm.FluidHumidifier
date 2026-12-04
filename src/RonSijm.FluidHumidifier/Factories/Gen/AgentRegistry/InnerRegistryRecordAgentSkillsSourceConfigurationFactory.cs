// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AgentRegistry;

public class InnerRegistryRecordAgentSkillsSourceConfigurationFactory(Action<Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration>
{

    internal InnerRegistryRecordS3SourceConfigurationFactory S3Factory { get; set; }

    protected override Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration Create()
    {
        var agentSkillsSourceConfigurationResult = CreateAgentSkillsSourceConfiguration();
        factoryAction?.Invoke(agentSkillsSourceConfigurationResult);

        return agentSkillsSourceConfigurationResult;
    }

    private Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration CreateAgentSkillsSourceConfiguration()
    {
        var agentSkillsSourceConfigurationResult = new Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration();

        return agentSkillsSourceConfigurationResult;
    }
    public override void CreateChildren(Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsSourceConfiguration result)
    {
        base.CreateChildren(result);

        result.S3 ??= S3Factory?.Build();
    }

} // End Of Class

public static class InnerRegistryRecordAgentSkillsSourceConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, InnerRegistryRecordS3SourceConfigurationFactory> WithS3(this InnerRegistryRecordAgentSkillsSourceConfigurationFactory parentFactory, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null)
    {
        parentFactory.S3Factory = new InnerRegistryRecordS3SourceConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3Factory);
    }

    public static CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1>(this CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2>(this CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2, T3, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3>(this CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2, T3, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T3, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsSourceConfigurationFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2, T3, T4, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3, T4>(this CombinedResult<InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2, T3, T4, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3, T4>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T3, T4, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T4, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRegistryRecordAgentSkillsSourceConfigurationFactory, InnerRegistryRecordS3SourceConfigurationFactory> WithS3<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRegistryRecordAgentSkillsSourceConfigurationFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3(combinedResult.T5, subFactoryAction).T2);
}
