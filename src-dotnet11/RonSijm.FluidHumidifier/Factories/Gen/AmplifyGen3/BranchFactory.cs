// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class BranchFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.Branch> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.Branch>(resourceName)
{

    protected override Humidifier.AmplifyGen3.Branch Create()
    {
        var branchResult = CreateBranch();
        factoryAction?.Invoke(branchResult);

        return branchResult;
    }

    private Humidifier.AmplifyGen3.Branch CreateBranch()
    {
        var branchResult = new Humidifier.AmplifyGen3.Branch
        {
            GivenName = InputResourceName,
        };

        return branchResult;
    }

} // End Of Class

public static class BranchFactoryExtensions
{
}
