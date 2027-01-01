// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerFlowFlowTagFactory(Action<Humidifier.QuickSight.FlowTypes.FlowTag> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.FlowTypes.FlowTag>
{

    protected override Humidifier.QuickSight.FlowTypes.FlowTag Create()
    {
        var flowTagResult = CreateFlowTag();
        factoryAction?.Invoke(flowTagResult);

        return flowTagResult;
    }

    private Humidifier.QuickSight.FlowTypes.FlowTag CreateFlowTag()
    {
        var flowTagResult = new Humidifier.QuickSight.FlowTypes.FlowTag();

        return flowTagResult;
    }

} // End Of Class

public static class InnerFlowFlowTagFactoryExtensions
{
}
