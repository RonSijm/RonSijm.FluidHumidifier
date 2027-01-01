// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.LakeFormation;

public class InnerDataLakeSettingsDataLakePrincipalFactory(Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> factoryAction = null) : SubResourceFactory<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal>
{

    protected override Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal Create()
    {
        var dataLakePrincipalResult = CreateDataLakePrincipal();
        factoryAction?.Invoke(dataLakePrincipalResult);

        return dataLakePrincipalResult;
    }

    private Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal CreateDataLakePrincipal()
    {
        var dataLakePrincipalResult = new Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal();

        return dataLakePrincipalResult;
    }

} // End Of Class

public static class InnerDataLakeSettingsDataLakePrincipalFactoryExtensions
{
}
