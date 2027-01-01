// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DataZone;

public class InnerProjectEnvironmentResolvedAccountFactory(Action<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount> factoryAction = null) : SubResourceFactory<Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount>
{

    protected override Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount Create()
    {
        var environmentResolvedAccountResult = CreateEnvironmentResolvedAccount();
        factoryAction?.Invoke(environmentResolvedAccountResult);

        return environmentResolvedAccountResult;
    }

    private Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount CreateEnvironmentResolvedAccount()
    {
        var environmentResolvedAccountResult = new Humidifier.DataZone.ProjectTypes.EnvironmentResolvedAccount();

        return environmentResolvedAccountResult;
    }

} // End Of Class

public static class InnerProjectEnvironmentResolvedAccountFactoryExtensions
{
}
