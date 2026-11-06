// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DirectConnect;

public class ResiliencyGroupFactory(string resourceName = null, Action<Humidifier.DirectConnect.ResiliencyGroup> factoryAction = null) : ResourceFactory<Humidifier.DirectConnect.ResiliencyGroup>(resourceName)
{

    protected override Humidifier.DirectConnect.ResiliencyGroup Create()
    {
        var resiliencyGroupResult = CreateResiliencyGroup();
        factoryAction?.Invoke(resiliencyGroupResult);

        return resiliencyGroupResult;
    }

    private Humidifier.DirectConnect.ResiliencyGroup CreateResiliencyGroup()
    {
        var resiliencyGroupResult = new Humidifier.DirectConnect.ResiliencyGroup
        {
            GivenName = InputResourceName,
        };

        return resiliencyGroupResult;
    }

} // End Of Class

public static class ResiliencyGroupFactoryExtensions
{
}
