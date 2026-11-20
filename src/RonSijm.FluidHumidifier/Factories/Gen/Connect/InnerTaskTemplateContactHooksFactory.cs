// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerTaskTemplateContactHooksFactory(Action<Humidifier.Connect.TaskTemplateTypes.ContactHooks> factoryAction = null) : SubResourceFactory<Humidifier.Connect.TaskTemplateTypes.ContactHooks>
{

    protected override Humidifier.Connect.TaskTemplateTypes.ContactHooks Create()
    {
        var contactHooksResult = CreateContactHooks();
        factoryAction?.Invoke(contactHooksResult);

        return contactHooksResult;
    }

    private Humidifier.Connect.TaskTemplateTypes.ContactHooks CreateContactHooks()
    {
        var contactHooksResult = new Humidifier.Connect.TaskTemplateTypes.ContactHooks();

        return contactHooksResult;
    }

} // End Of Class

public static class InnerTaskTemplateContactHooksFactoryExtensions
{
}
