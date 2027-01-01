// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.LakeFormation;

public class InnerPermissionsTableResourceFactory(Action<Humidifier.LakeFormation.PermissionsTypes.TableResource> factoryAction = null) : SubResourceFactory<Humidifier.LakeFormation.PermissionsTypes.TableResource>
{

    protected override Humidifier.LakeFormation.PermissionsTypes.TableResource Create()
    {
        var tableResourceResult = CreateTableResource();
        factoryAction?.Invoke(tableResourceResult);

        return tableResourceResult;
    }

    private Humidifier.LakeFormation.PermissionsTypes.TableResource CreateTableResource()
    {
        var tableResourceResult = new Humidifier.LakeFormation.PermissionsTypes.TableResource();

        return tableResourceResult;
    }

} // End Of Class

public static class InnerPermissionsTableResourceFactoryExtensions
{
}
