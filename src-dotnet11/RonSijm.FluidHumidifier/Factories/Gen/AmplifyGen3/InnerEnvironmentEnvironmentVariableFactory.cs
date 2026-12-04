// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentEnvironmentVariableFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable Create()
    {
        var environmentVariableResult = CreateEnvironmentVariable();
        factoryAction?.Invoke(environmentVariableResult);

        return environmentVariableResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable CreateEnvironmentVariable()
    {
        var environmentVariableResult = new Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentVariable();

        return environmentVariableResult;
    }

} // End Of Class

public static class InnerEnvironmentEnvironmentVariableFactoryExtensions
{
}
