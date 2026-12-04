// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class AliasFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.Alias> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.Alias>(resourceName)
{

    protected override Humidifier.AmplifyGen3.Alias Create()
    {
        var aliasResult = CreateAlias();
        factoryAction?.Invoke(aliasResult);

        return aliasResult;
    }

    private Humidifier.AmplifyGen3.Alias CreateAlias()
    {
        var aliasResult = new Humidifier.AmplifyGen3.Alias
        {
            GivenName = InputResourceName,
        };

        return aliasResult;
    }

} // End Of Class

public static class AliasFactoryExtensions
{
}
