// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerDomainAssociationAliasRoutingFactory(Action<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting>
{

    protected override Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting Create()
    {
        var aliasRoutingResult = CreateAliasRouting();
        factoryAction?.Invoke(aliasRoutingResult);

        return aliasRoutingResult;
    }

    private Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting CreateAliasRouting()
    {
        var aliasRoutingResult = new Humidifier.AmplifyGen3.DomainAssociationTypes.AliasRouting();

        return aliasRoutingResult;
    }

} // End Of Class

public static class InnerDomainAssociationAliasRoutingFactoryExtensions
{
}
