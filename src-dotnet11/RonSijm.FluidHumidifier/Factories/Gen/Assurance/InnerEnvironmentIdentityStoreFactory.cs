// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Assurance;

public class InnerEnvironmentIdentityStoreFactory(Action<Humidifier.Assurance.EnvironmentTypes.IdentityStore> factoryAction = null) : SubResourceFactory<Humidifier.Assurance.EnvironmentTypes.IdentityStore>
{

    protected override Humidifier.Assurance.EnvironmentTypes.IdentityStore Create()
    {
        var identityStoreResult = CreateIdentityStore();
        factoryAction?.Invoke(identityStoreResult);

        return identityStoreResult;
    }

    private Humidifier.Assurance.EnvironmentTypes.IdentityStore CreateIdentityStore()
    {
        var identityStoreResult = new Humidifier.Assurance.EnvironmentTypes.IdentityStore();

        return identityStoreResult;
    }

} // End Of Class

public static class InnerEnvironmentIdentityStoreFactoryExtensions
{
}
