// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerClusterTimespecFactory(Action<Humidifier.DSQL.ClusterTypes.Timespec> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.ClusterTypes.Timespec>
{

    protected override Humidifier.DSQL.ClusterTypes.Timespec Create()
    {
        var timespecResult = CreateTimespec();
        factoryAction?.Invoke(timespecResult);

        return timespecResult;
    }

    private Humidifier.DSQL.ClusterTypes.Timespec CreateTimespec()
    {
        var timespecResult = new Humidifier.DSQL.ClusterTypes.Timespec();

        return timespecResult;
    }

} // End Of Class

public static class InnerClusterTimespecFactoryExtensions
{
}
