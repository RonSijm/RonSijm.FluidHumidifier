// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Config;

public class InnerConformancePackScopeFactory(Action<Humidifier.Config.ConformancePackTypes.Scope> factoryAction = null) : SubResourceFactory<Humidifier.Config.ConformancePackTypes.Scope>
{

    protected override Humidifier.Config.ConformancePackTypes.Scope Create()
    {
        var scopeResult = CreateScope();
        factoryAction?.Invoke(scopeResult);

        return scopeResult;
    }

    private Humidifier.Config.ConformancePackTypes.Scope CreateScope()
    {
        var scopeResult = new Humidifier.Config.ConformancePackTypes.Scope();

        return scopeResult;
    }

} // End Of Class

public static class InnerConformancePackScopeFactoryExtensions
{
}
