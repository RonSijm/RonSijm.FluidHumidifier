// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class ContactFlowAliasFactory(string resourceName = null, Action<Humidifier.Connect.ContactFlowAlias> factoryAction = null) : ResourceFactory<Humidifier.Connect.ContactFlowAlias>(resourceName)
{

    protected override Humidifier.Connect.ContactFlowAlias Create()
    {
        var contactFlowAliasResult = CreateContactFlowAlias();
        factoryAction?.Invoke(contactFlowAliasResult);

        return contactFlowAliasResult;
    }

    private Humidifier.Connect.ContactFlowAlias CreateContactFlowAlias()
    {
        var contactFlowAliasResult = new Humidifier.Connect.ContactFlowAlias
        {
            GivenName = InputResourceName,
        };

        return contactFlowAliasResult;
    }

} // End Of Class

public static class ContactFlowAliasFactoryExtensions
{
}
