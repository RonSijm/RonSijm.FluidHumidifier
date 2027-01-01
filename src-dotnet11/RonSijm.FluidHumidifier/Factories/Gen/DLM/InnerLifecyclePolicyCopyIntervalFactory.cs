// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DLM;

public class InnerLifecyclePolicyCopyIntervalFactory(Action<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval> factoryAction = null) : SubResourceFactory<Humidifier.DLM.LifecyclePolicyTypes.CopyInterval>
{

    protected override Humidifier.DLM.LifecyclePolicyTypes.CopyInterval Create()
    {
        var copyIntervalResult = CreateCopyInterval();
        factoryAction?.Invoke(copyIntervalResult);

        return copyIntervalResult;
    }

    private Humidifier.DLM.LifecyclePolicyTypes.CopyInterval CreateCopyInterval()
    {
        var copyIntervalResult = new Humidifier.DLM.LifecyclePolicyTypes.CopyInterval();

        return copyIntervalResult;
    }

} // End Of Class

public static class InnerLifecyclePolicyCopyIntervalFactoryExtensions
{
}
