// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AgentRegistry;

public class InnerRegistryRecordAgentSkillsPackageDescriptorFactory(Action<Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor> factoryAction = null) : SubResourceFactory<Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor>
{

    internal InnerRegistryRecordSkillMdSourceFactory SourceFactory { get; set; }

    protected override Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor Create()
    {
        var agentSkillsPackageDescriptorResult = CreateAgentSkillsPackageDescriptor();
        factoryAction?.Invoke(agentSkillsPackageDescriptorResult);

        return agentSkillsPackageDescriptorResult;
    }

    private Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor CreateAgentSkillsPackageDescriptor()
    {
        var agentSkillsPackageDescriptorResult = new Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor();

        return agentSkillsPackageDescriptorResult;
    }
    public override void CreateChildren(Humidifier.AgentRegistry.RegistryRecordTypes.AgentSkillsPackageDescriptor result)
    {
        base.CreateChildren(result);

        result.Source ??= SourceFactory?.Build();
    }

} // End Of Class

public static class InnerRegistryRecordAgentSkillsPackageDescriptorFactoryExtensions
{
    public static CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, InnerRegistryRecordSkillMdSourceFactory> WithSource(this InnerRegistryRecordAgentSkillsPackageDescriptorFactory parentFactory, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null)
    {
        parentFactory.SourceFactory = new InnerRegistryRecordSkillMdSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SourceFactory);
    }

    public static CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1>(this CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2>(this CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2, T3, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2, T3, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T3, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T3> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsPackageDescriptorFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2, T3, T4, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2, T3, T4, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T3, T4, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T4, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, T4> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRegistryRecordAgentSkillsPackageDescriptorFactory, InnerRegistryRecordSkillMdSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRegistryRecordAgentSkillsPackageDescriptorFactory> combinedResult, Action<Humidifier.AgentRegistry.RegistryRecordTypes.SkillMdSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T5, subFactoryAction).T2);
}
