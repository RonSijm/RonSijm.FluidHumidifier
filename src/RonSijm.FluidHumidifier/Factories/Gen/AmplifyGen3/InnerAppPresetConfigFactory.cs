// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppPresetConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.PresetConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.PresetConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.PresetConfig Create()
    {
        var presetConfigResult = CreatePresetConfig();
        factoryAction?.Invoke(presetConfigResult);

        return presetConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.PresetConfig CreatePresetConfig()
    {
        var presetConfigResult = new Humidifier.AmplifyGen3.AppTypes.PresetConfig();

        return presetConfigResult;
    }

} // End Of Class

public static class InnerAppPresetConfigFactoryExtensions
{
}
