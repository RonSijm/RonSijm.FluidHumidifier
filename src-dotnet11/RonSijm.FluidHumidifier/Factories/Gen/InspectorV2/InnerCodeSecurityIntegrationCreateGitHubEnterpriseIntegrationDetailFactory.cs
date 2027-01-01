// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory(Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail>
{

    internal InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory vpcConfigurationFactory { get; set; }

    protected override Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail Create()
    {
        var createGitHubEnterpriseIntegrationDetailResult = CreateCreateGitHubEnterpriseIntegrationDetail();
        factoryAction?.Invoke(createGitHubEnterpriseIntegrationDetailResult);

        return createGitHubEnterpriseIntegrationDetailResult;
    }

    private Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail CreateCreateGitHubEnterpriseIntegrationDetail()
    {
        var createGitHubEnterpriseIntegrationDetailResult = new Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail();

        return createGitHubEnterpriseIntegrationDetailResult;
    }
    public override void CreateChildren(Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CreateGitHubEnterpriseIntegrationDetail result)
    {
        base.CreateChildren(result);

        result.vpcConfiguration ??= vpcConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactoryExtensions
{
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration(this InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory parentFactory, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null)
    {
        parentFactory.vpcConfigurationFactory = new InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.vpcConfigurationFactory);
    }

    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T3, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T3> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T3, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T3, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T4, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, T4> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory, InnerCodeSecurityIntegrationCodeSecurityIntegrationVpcConfigurationFactory> WithvpcConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCodeSecurityIntegrationCreateGitHubEnterpriseIntegrationDetailFactory> combinedResult, Action<Humidifier.InspectorV2.CodeSecurityIntegrationTypes.CodeSecurityIntegrationVpcConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithvpcConfiguration(combinedResult.T5, subFactoryAction).T2);
}
