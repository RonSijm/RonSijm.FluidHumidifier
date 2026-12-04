// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RedshiftServerless;

public class InnerExpressConfigurationConfigParameterFactory(Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter> factoryAction = null) : SubResourceFactory<Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter>
{

    protected override Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter Create()
    {
        var configParameterResult = CreateConfigParameter();
        factoryAction?.Invoke(configParameterResult);

        return configParameterResult;
    }

    private Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter CreateConfigParameter()
    {
        var configParameterResult = new Humidifier.RedshiftServerless.ExpressConfigurationTypes.ConfigParameter();

        return configParameterResult;
    }

} // End Of Class

public static class InnerExpressConfigurationConfigParameterFactoryExtensions
{
}
