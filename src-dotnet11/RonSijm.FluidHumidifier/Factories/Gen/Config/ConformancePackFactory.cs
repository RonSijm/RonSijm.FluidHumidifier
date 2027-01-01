// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Config;

public class ConformancePackFactory(string resourceName = null, Action<Humidifier.Config.ConformancePack> factoryAction = null) : ResourceFactory<Humidifier.Config.ConformancePack>(resourceName)
{

    internal InnerConformancePackScopeFactory ScopeFactory { get; set; }

    internal InnerConformancePackTemplateSSMDocumentDetailsFactory TemplateSSMDocumentDetailsFactory { get; set; }

    internal InnerConformancePackSourceFactory SourceFactory { get; set; }

    protected override Humidifier.Config.ConformancePack Create()
    {
        var conformancePackResult = CreateConformancePack();
        factoryAction?.Invoke(conformancePackResult);

        return conformancePackResult;
    }

    private Humidifier.Config.ConformancePack CreateConformancePack()
    {
        var conformancePackResult = new Humidifier.Config.ConformancePack
        {
            GivenName = InputResourceName,
        };

        return conformancePackResult;
    }
    public override void CreateChildren(Humidifier.Config.ConformancePack result)
    {
        base.CreateChildren(result);

        result.Scope ??= ScopeFactory?.Build();
        result.TemplateSSMDocumentDetails ??= TemplateSSMDocumentDetailsFactory?.Build();
        result.Source ??= SourceFactory?.Build();
    }

} // End Of Class

public static class ConformancePackFactoryExtensions
{
    public static CombinedResult<ConformancePackFactory, InnerConformancePackScopeFactory> WithScope(this ConformancePackFactory parentFactory, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null)
    {
        parentFactory.ScopeFactory = new InnerConformancePackScopeFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScopeFactory);
    }

    public static CombinedResult<ConformancePackFactory, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails(this ConformancePackFactory parentFactory, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null)
    {
        parentFactory.TemplateSSMDocumentDetailsFactory = new InnerConformancePackTemplateSSMDocumentDetailsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TemplateSSMDocumentDetailsFactory);
    }

    public static CombinedResult<ConformancePackFactory, InnerConformancePackSourceFactory> WithSource(this ConformancePackFactory parentFactory, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null)
    {
        parentFactory.SourceFactory = new InnerConformancePackSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SourceFactory);
    }

    public static CombinedResult<ConformancePackFactory, T1, InnerConformancePackScopeFactory> WithScope<T1>(this CombinedResult<ConformancePackFactory, T1> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, WithScope(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, InnerConformancePackScopeFactory> WithScope<T1>(this CombinedResult<T1, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, WithScope(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, InnerConformancePackScopeFactory> WithScope<T1, T2>(this CombinedResult<ConformancePackFactory, T1, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, InnerConformancePackScopeFactory> WithScope<T1, T2>(this CombinedResult<T1, ConformancePackFactory, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, InnerConformancePackScopeFactory> WithScope<T1, T2>(this CombinedResult<T1, T2, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, InnerConformancePackScopeFactory> WithScope<T1, T2, T3>(this CombinedResult<ConformancePackFactory, T1, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, InnerConformancePackScopeFactory> WithScope<T1, T2, T3>(this CombinedResult<T1, ConformancePackFactory, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, InnerConformancePackScopeFactory> WithScope<T1, T2, T3>(this CombinedResult<T1, T2, ConformancePackFactory, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, InnerConformancePackScopeFactory> WithScope<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, T4, InnerConformancePackScopeFactory> WithScope<T1, T2, T3, T4>(this CombinedResult<ConformancePackFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, T4, InnerConformancePackScopeFactory> WithScope<T1, T2, T3, T4>(this CombinedResult<T1, ConformancePackFactory, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, T4, InnerConformancePackScopeFactory> WithScope<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConformancePackFactory, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, T4, InnerConformancePackScopeFactory> WithScope<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConformancePackFactory, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConformancePackFactory, InnerConformancePackScopeFactory> WithScope<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Scope> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScope(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1>(this CombinedResult<ConformancePackFactory, T1> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1>(this CombinedResult<T1, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2>(this CombinedResult<ConformancePackFactory, T1, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2>(this CombinedResult<T1, ConformancePackFactory, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2>(this CombinedResult<T1, T2, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3>(this CombinedResult<ConformancePackFactory, T1, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3>(this CombinedResult<T1, ConformancePackFactory, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3>(this CombinedResult<T1, T2, ConformancePackFactory, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, T4, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3, T4>(this CombinedResult<ConformancePackFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, T4, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3, T4>(this CombinedResult<T1, ConformancePackFactory, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, T4, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConformancePackFactory, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, T4, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConformancePackFactory, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConformancePackFactory, InnerConformancePackTemplateSSMDocumentDetailsFactory> WithTemplateSSMDocumentDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.TemplateSSMDocumentDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTemplateSSMDocumentDetails(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, InnerConformancePackSourceFactory> WithSource<T1>(this CombinedResult<ConformancePackFactory, T1> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, InnerConformancePackSourceFactory> WithSource<T1>(this CombinedResult<T1, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, InnerConformancePackSourceFactory> WithSource<T1, T2>(this CombinedResult<ConformancePackFactory, T1, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, InnerConformancePackSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, ConformancePackFactory, T2> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, InnerConformancePackSourceFactory> WithSource<T1, T2>(this CombinedResult<T1, T2, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, InnerConformancePackSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<ConformancePackFactory, T1, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, InnerConformancePackSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, ConformancePackFactory, T2, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, InnerConformancePackSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, ConformancePackFactory, T3> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, InnerConformancePackSourceFactory> WithSource<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConformancePackFactory, T1, T2, T3, T4, InnerConformancePackSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<ConformancePackFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConformancePackFactory, T2, T3, T4, InnerConformancePackSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, ConformancePackFactory, T2, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConformancePackFactory, T3, T4, InnerConformancePackSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConformancePackFactory, T3, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConformancePackFactory, T4, InnerConformancePackSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConformancePackFactory, T4> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConformancePackFactory, InnerConformancePackSourceFactory> WithSource<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConformancePackFactory> combinedResult, Action<Humidifier.Config.ConformancePackTypes.Source> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSource(combinedResult.T5, subFactoryAction).T2);
}
