// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ImageBuilder;

public class InnerImageScanResultConditionFactory(Action<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition> factoryAction = null) : SubResourceFactory<Humidifier.ImageBuilder.ImageTypes.ScanResultCondition>
{

    protected override Humidifier.ImageBuilder.ImageTypes.ScanResultCondition Create()
    {
        var scanResultConditionResult = CreateScanResultCondition();
        factoryAction?.Invoke(scanResultConditionResult);

        return scanResultConditionResult;
    }

    private Humidifier.ImageBuilder.ImageTypes.ScanResultCondition CreateScanResultCondition()
    {
        var scanResultConditionResult = new Humidifier.ImageBuilder.ImageTypes.ScanResultCondition();

        return scanResultConditionResult;
    }

} // End Of Class

public static class InnerImageScanResultConditionFactoryExtensions
{
}
