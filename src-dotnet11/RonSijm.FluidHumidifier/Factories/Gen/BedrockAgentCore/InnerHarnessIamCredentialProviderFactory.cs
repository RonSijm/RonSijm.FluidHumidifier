// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerHarnessIamCredentialProviderFactory(Action<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider>
{

    protected override Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider Create()
    {
        var iamCredentialProviderResult = CreateIamCredentialProvider();
        factoryAction?.Invoke(iamCredentialProviderResult);

        return iamCredentialProviderResult;
    }

    private Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider CreateIamCredentialProvider()
    {
        var iamCredentialProviderResult = new Humidifier.BedrockAgentCore.HarnessTypes.IamCredentialProvider();

        return iamCredentialProviderResult;
    }

} // End Of Class

public static class InnerHarnessIamCredentialProviderFactoryExtensions
{
}
