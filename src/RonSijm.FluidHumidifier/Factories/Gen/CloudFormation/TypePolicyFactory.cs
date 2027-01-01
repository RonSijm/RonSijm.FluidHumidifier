// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudFormation;

public class TypePolicyFactory(string resourceName = null, Action<Humidifier.CloudFormation.TypePolicy> factoryAction = null) : ResourceFactory<Humidifier.CloudFormation.TypePolicy>(resourceName)
{

    protected override Humidifier.CloudFormation.TypePolicy Create()
    {
        var typePolicyResult = CreateTypePolicy();
        factoryAction?.Invoke(typePolicyResult);

        return typePolicyResult;
    }

    private Humidifier.CloudFormation.TypePolicy CreateTypePolicy()
    {
        var typePolicyResult = new Humidifier.CloudFormation.TypePolicy
        {
            GivenName = InputResourceName,
        };

        return typePolicyResult;
    }

} // End Of Class

public static class TypePolicyFactoryExtensions
{
}
