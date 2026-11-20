// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class FcaPolicyAssociationFactory(string resourceName = null, Action<Humidifier.EC2.FcaPolicyAssociation> factoryAction = null) : ResourceFactory<Humidifier.EC2.FcaPolicyAssociation>(resourceName)
{

    protected override Humidifier.EC2.FcaPolicyAssociation Create()
    {
        var fcaPolicyAssociationResult = CreateFcaPolicyAssociation();
        factoryAction?.Invoke(fcaPolicyAssociationResult);

        return fcaPolicyAssociationResult;
    }

    private Humidifier.EC2.FcaPolicyAssociation CreateFcaPolicyAssociation()
    {
        var fcaPolicyAssociationResult = new Humidifier.EC2.FcaPolicyAssociation
        {
            GivenName = InputResourceName,
        };

        return fcaPolicyAssociationResult;
    }

} // End Of Class

public static class FcaPolicyAssociationFactoryExtensions
{
}
