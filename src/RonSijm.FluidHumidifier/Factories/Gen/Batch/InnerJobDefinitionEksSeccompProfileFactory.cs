// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Batch;

public class InnerJobDefinitionEksSeccompProfileFactory(Action<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile> factoryAction = null) : SubResourceFactory<Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile>
{

    protected override Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile Create()
    {
        var eksSeccompProfileResult = CreateEksSeccompProfile();
        factoryAction?.Invoke(eksSeccompProfileResult);

        return eksSeccompProfileResult;
    }

    private Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile CreateEksSeccompProfile()
    {
        var eksSeccompProfileResult = new Humidifier.Batch.JobDefinitionTypes.EksSeccompProfile();

        return eksSeccompProfileResult;
    }

} // End Of Class

public static class InnerJobDefinitionEksSeccompProfileFactoryExtensions
{
}
