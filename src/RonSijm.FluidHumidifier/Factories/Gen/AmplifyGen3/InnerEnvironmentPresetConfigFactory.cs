// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentPresetConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig Create()
    {
        var presetConfigResult = CreatePresetConfig();
        factoryAction?.Invoke(presetConfigResult);

        return presetConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig CreatePresetConfig()
    {
        var presetConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.PresetConfig();

        return presetConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentPresetConfigFactoryExtensions
{
}
