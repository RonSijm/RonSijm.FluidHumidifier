// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class InnerUserPoolAcrLevelConfigFactory(Action<Humidifier.Cognito.UserPoolTypes.AcrLevelConfig> factoryAction = null) : SubResourceFactory<Humidifier.Cognito.UserPoolTypes.AcrLevelConfig>
{

    protected override Humidifier.Cognito.UserPoolTypes.AcrLevelConfig Create()
    {
        var acrLevelConfigResult = CreateAcrLevelConfig();
        factoryAction?.Invoke(acrLevelConfigResult);

        return acrLevelConfigResult;
    }

    private Humidifier.Cognito.UserPoolTypes.AcrLevelConfig CreateAcrLevelConfig()
    {
        var acrLevelConfigResult = new Humidifier.Cognito.UserPoolTypes.AcrLevelConfig();

        return acrLevelConfigResult;
    }

} // End Of Class

public static class InnerUserPoolAcrLevelConfigFactoryExtensions
{
}
