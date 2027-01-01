// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SES;

public class InnerConfigurationSetContactListOptionsFactory(Action<Humidifier.SES.ConfigurationSetTypes.ContactListOptions> factoryAction = null) : SubResourceFactory<Humidifier.SES.ConfigurationSetTypes.ContactListOptions>
{

    internal InnerConfigurationSetListManagementOptionsFactory ListManagementOptionsFactory { get; set; }

    protected override Humidifier.SES.ConfigurationSetTypes.ContactListOptions Create()
    {
        var contactListOptionsResult = CreateContactListOptions();
        factoryAction?.Invoke(contactListOptionsResult);

        return contactListOptionsResult;
    }

    private Humidifier.SES.ConfigurationSetTypes.ContactListOptions CreateContactListOptions()
    {
        var contactListOptionsResult = new Humidifier.SES.ConfigurationSetTypes.ContactListOptions();

        return contactListOptionsResult;
    }
    public override void CreateChildren(Humidifier.SES.ConfigurationSetTypes.ContactListOptions result)
    {
        base.CreateChildren(result);

        result.ListManagementOptions ??= ListManagementOptionsFactory?.Build();
    }

} // End Of Class

public static class InnerConfigurationSetContactListOptionsFactoryExtensions
{
    public static CombinedResult<InnerConfigurationSetContactListOptionsFactory, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions(this InnerConfigurationSetContactListOptionsFactory parentFactory, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null)
    {
        parentFactory.ListManagementOptionsFactory = new InnerConfigurationSetListManagementOptionsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ListManagementOptionsFactory);
    }

    public static CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1>(this CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithListManagementOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1>(this CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, WithListManagementOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2>(this CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2>(this CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2>(this CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2, T3, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3>(this CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2, T3, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3>(this CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory, T3, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3>(this CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConfigurationSetContactListOptionsFactory, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConfigurationSetContactListOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2, T3, T4, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3, T4>(this CombinedResult<InnerConfigurationSetContactListOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2, T3, T4, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3, T4>(this CombinedResult<T1, InnerConfigurationSetContactListOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory, T3, T4, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConfigurationSetContactListOptionsFactory, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConfigurationSetContactListOptionsFactory, T4, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConfigurationSetContactListOptionsFactory, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConfigurationSetContactListOptionsFactory, InnerConfigurationSetListManagementOptionsFactory> WithListManagementOptions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConfigurationSetContactListOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithListManagementOptions(combinedResult.T5, subFactoryAction).T2);
}
