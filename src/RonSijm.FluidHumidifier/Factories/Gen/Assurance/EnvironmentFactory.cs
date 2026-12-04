// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Assurance;

public class EnvironmentFactory(string resourceName = null, Action<Humidifier.Assurance.Environment> factoryAction = null) : ResourceFactory<Humidifier.Assurance.Environment>(resourceName)
{

    internal InnerEnvironmentIdentityStoreFactory IdentityStoreFactory { get; set; }

    protected override Humidifier.Assurance.Environment Create()
    {
        var environmentResult = CreateEnvironment();
        factoryAction?.Invoke(environmentResult);

        return environmentResult;
    }

    private Humidifier.Assurance.Environment CreateEnvironment()
    {
        var environmentResult = new Humidifier.Assurance.Environment
        {
            GivenName = InputResourceName,
        };

        return environmentResult;
    }
    public override void CreateChildren(Humidifier.Assurance.Environment result)
    {
        base.CreateChildren(result);

        result.IdentityStore ??= IdentityStoreFactory?.Build();
    }

} // End Of Class

public static class EnvironmentFactoryExtensions
{
    public static CombinedResult<EnvironmentFactory, InnerEnvironmentIdentityStoreFactory> WithIdentityStore(this EnvironmentFactory parentFactory, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null)
    {
        parentFactory.IdentityStoreFactory = new InnerEnvironmentIdentityStoreFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.IdentityStoreFactory);
    }

    public static CombinedResult<EnvironmentFactory, T1, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1>(this CombinedResult<EnvironmentFactory, T1> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, WithIdentityStore(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, EnvironmentFactory, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1>(this CombinedResult<T1, EnvironmentFactory> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, WithIdentityStore(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<EnvironmentFactory, T1, T2, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2>(this CombinedResult<EnvironmentFactory, T1, T2> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, EnvironmentFactory, T2, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2>(this CombinedResult<T1, EnvironmentFactory, T2> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, EnvironmentFactory, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2>(this CombinedResult<T1, T2, EnvironmentFactory> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<EnvironmentFactory, T1, T2, T3, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3>(this CombinedResult<EnvironmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, EnvironmentFactory, T2, T3, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3>(this CombinedResult<T1, EnvironmentFactory, T2, T3> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, EnvironmentFactory, T3, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3>(this CombinedResult<T1, T2, EnvironmentFactory, T3> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, EnvironmentFactory, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3>(this CombinedResult<T1, T2, T3, EnvironmentFactory> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<EnvironmentFactory, T1, T2, T3, T4, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3, T4>(this CombinedResult<EnvironmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, EnvironmentFactory, T2, T3, T4, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3, T4>(this CombinedResult<T1, EnvironmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, EnvironmentFactory, T3, T4, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3, T4>(this CombinedResult<T1, T2, EnvironmentFactory, T3, T4> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, EnvironmentFactory, T4, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, EnvironmentFactory, T4> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, EnvironmentFactory, InnerEnvironmentIdentityStoreFactory> WithIdentityStore<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, EnvironmentFactory> combinedResult, Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIdentityStore(combinedResult.T5, subFactoryAction).T2);
}
