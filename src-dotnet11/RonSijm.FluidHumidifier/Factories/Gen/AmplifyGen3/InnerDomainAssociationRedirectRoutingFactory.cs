// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerDomainAssociationRedirectRoutingFactory(Action<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting>
{

    protected override Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting Create()
    {
        var redirectRoutingResult = CreateRedirectRouting();
        factoryAction?.Invoke(redirectRoutingResult);

        return redirectRoutingResult;
    }

    private Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting CreateRedirectRouting()
    {
        var redirectRoutingResult = new Humidifier.AmplifyGen3.DomainAssociationTypes.RedirectRouting();

        return redirectRoutingResult;
    }

} // End Of Class

public static class InnerDomainAssociationRedirectRoutingFactoryExtensions
{
}
