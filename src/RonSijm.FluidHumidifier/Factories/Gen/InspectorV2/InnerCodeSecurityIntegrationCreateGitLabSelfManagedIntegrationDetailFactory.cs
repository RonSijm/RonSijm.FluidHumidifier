// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory(Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail>
{

    internal InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory vpcConfigurationFactory { get; set; }

    protected override Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail Create()
    {
        var createGitLabSelfManagedIntegrationDetailResult = CreateCreateGitLabSelfManagedIntegrationDetail();
        factoryAction?.Invoke(createGitLabSelfManagedIntegrationDetailResult);

        return createGitLabSelfManagedIntegrationDetailResult;
    }

    private Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail CreateCreateGitLabSelfManagedIntegrationDetail()
    {
        var createGitLabSelfManagedIntegrationDetailResult = new Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail();

        return createGitLabSelfManagedIntegrationDetailResult;
    }
    public override void CreateChildren(Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitLabSelfManagedIntegrationDetail result)
    {
        base.CreateChildren(result);

        result.vpcConfiguration ??= vpcConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactoryExtensions
{
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration(this InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory parentFactory, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null)
    {
        parentFactory.vpcConfigurationFactory = new InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.vpcConfigurationFactory);
    }

    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCodeSecurityIntegrationCreateGitLabSelfManagedIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T5, subFactoryAction).T2);
}
