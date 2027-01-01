// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DataZone;

public class InnerProjectEnvironmentConfigurationUserParameterFactory(Action<Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter> factoryAction = null) : SubResourceFactory<Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter>
{

    internal InnerProjectEnvironmentResolvedAccountFactory EnvironmentResolvedAccountFactory { get; set; }

    protected override Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter Create()
    {
        var environmentConfigurationUserParameterResult = CreateEnvironmentConfigurationUserParameter();
        factoryAction?.Invoke(environmentConfigurationUserParameterResult);

        return environmentConfigurationUserParameterResult;
    }

    private Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter CreateEnvironmentConfigurationUserParameter()
    {
        var environmentConfigurationUserParameterResult = new Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter();

        return environmentConfigurationUserParameterResult;
    }
    public override void CreateChildren(Humidifier.DataZone.ProjectTypes.EnvironmentConfigurationUserParameter result)
    {
        base.CreateChildren(result);

        result.EnvironmentResolvedAccount ??= EnvironmentResolvedAccountFactory?.Build();
    }

} // End Of Class

public static class InnerProjectEnvironmentConfigurationUserParameterFactoryExtensions
{
    public static CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount(this InnerProjectEnvironmentConfigurationUserParameterFactory parentFactory, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null)
    {
        parentFactory.EnvironmentResolvedAccountFactory = new InnerProjectEnvironmentResolvedAccountFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EnvironmentResolvedAccountFactory);
    }

    public static CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1>(this CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1>(this CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2>(this CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2>(this CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2>(this CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2, T3, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3>(this CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2, T3> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2, T3, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3>(this CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2, T3> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory, T3, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3>(this CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory, T3> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProjectEnvironmentConfigurationUserParameterFactory, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerProjectEnvironmentConfigurationUserParameterFactory> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2, T3, T4, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3, T4>(this CombinedResult<InnerProjectEnvironmentConfigurationUserParameterFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2, T3, T4, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3, T4>(this CombinedResult<T1, InnerProjectEnvironmentConfigurationUserParameterFactory, T2, T3, T4> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory, T3, T4, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerProjectEnvironmentConfigurationUserParameterFactory, T3, T4> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerProjectEnvironmentConfigurationUserParameterFactory, T4, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerProjectEnvironmentConfigurationUserParameterFactory, T4> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerProjectEnvironmentConfigurationUserParameterFactory, InnerProjectEnvironmentResolvedAccountFactory> WithEnvironmentResolvedAccount<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerProjectEnvironmentConfigurationUserParameterFactory> combinedResult, Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEnvironmentResolvedAccount(combinedResult.T5, subFactoryAction).T2);
}
