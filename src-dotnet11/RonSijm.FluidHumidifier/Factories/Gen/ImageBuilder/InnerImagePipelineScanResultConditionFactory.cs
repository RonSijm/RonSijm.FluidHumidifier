// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ImageBuilder;

public class InnerImagePipelineScanResultConditionFactory(Action<Humidifier.ImageBuilder.ImagePipelineTypes.ScanResultCondition> factoryAction = null) : SubResourceFactory<Humidifier.ImageBuilder.ImagePipelineTypes.ScanResultCondition>
{

    protected override Humidifier.ImageBuilder.ImagePipelineTypes.ScanResultCondition Create()
    {
        var scanResultConditionResult = CreateScanResultCondition();
        factoryAction?.Invoke(scanResultConditionResult);

        return scanResultConditionResult;
    }

    private Humidifier.ImageBuilder.ImagePipelineTypes.ScanResultCondition CreateScanResultCondition()
    {
        var scanResultConditionResult = new Humidifier.ImageBuilder.ImagePipelineTypes.ScanResultCondition();

        return scanResultConditionResult;
    }

} // End Of Class

public static class InnerImagePipelineScanResultConditionFactoryExtensions
{
}
