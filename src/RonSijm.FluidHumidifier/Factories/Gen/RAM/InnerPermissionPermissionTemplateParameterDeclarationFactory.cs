// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RAM;

public class InnerPermissionPermissionTemplateParameterDeclarationFactory(Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> factoryAction = null) : SubResourceFactory<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration>
{

    protected override Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration Create()
    {
        var permissionTemplateParameterDeclarationResult = CreatePermissionTemplateParameterDeclaration();
        factoryAction?.Invoke(permissionTemplateParameterDeclarationResult);

        return permissionTemplateParameterDeclarationResult;
    }

    private Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration CreatePermissionTemplateParameterDeclaration()
    {
        var permissionTemplateParameterDeclarationResult = new Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration();

        return permissionTemplateParameterDeclarationResult;
    }

} // End Of Class

public static class InnerPermissionPermissionTemplateParameterDeclarationFactoryExtensions
{
}
