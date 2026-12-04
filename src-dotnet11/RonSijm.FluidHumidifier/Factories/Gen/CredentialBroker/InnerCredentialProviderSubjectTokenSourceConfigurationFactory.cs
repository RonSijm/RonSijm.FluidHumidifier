// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderSubjectTokenSourceConfigurationFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration>
{

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration Create()
    {
        var subjectTokenSourceConfigurationResult = CreateSubjectTokenSourceConfiguration();
        factoryAction?.Invoke(subjectTokenSourceConfigurationResult);

        return subjectTokenSourceConfigurationResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration CreateSubjectTokenSourceConfiguration()
    {
        var subjectTokenSourceConfigurationResult = new Humidifier.CredentialBroker.CredentialProviderTypes.SubjectTokenSourceConfiguration();

        return subjectTokenSourceConfigurationResult;
    }

} // End Of Class

public static class InnerCredentialProviderSubjectTokenSourceConfigurationFactoryExtensions
{
}
