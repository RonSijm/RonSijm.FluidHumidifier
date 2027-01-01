// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RAM;

public class InnerPermissionAssociationPermissionTemplateParameterFactory(Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> factoryAction = null) : SubResourceFactory<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter>
{

    protected override Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter Create()
    {
        var permissionTemplateParameterResult = CreatePermissionTemplateParameter();
        factoryAction?.Invoke(permissionTemplateParameterResult);

        return permissionTemplateParameterResult;
    }

    private Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter CreatePermissionTemplateParameter()
    {
        var permissionTemplateParameterResult = new Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter();

        return permissionTemplateParameterResult;
    }

} // End Of Class

public static class InnerPermissionAssociationPermissionTemplateParameterFactoryExtensions
{
}
