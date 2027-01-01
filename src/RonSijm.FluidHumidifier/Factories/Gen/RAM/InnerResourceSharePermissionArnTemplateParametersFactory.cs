// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RAM;

public class InnerResourceSharePermissionArnTemplateParametersFactory(Action<Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters> factoryAction = null) : SubResourceFactory<Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters>
{

    protected override Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters Create()
    {
        var permissionArnTemplateParametersResult = CreatePermissionArnTemplateParameters();
        factoryAction?.Invoke(permissionArnTemplateParametersResult);

        return permissionArnTemplateParametersResult;
    }

    private Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters CreatePermissionArnTemplateParameters()
    {
        var permissionArnTemplateParametersResult = new Humidifier.RAM.ResourceShareTypes.PermissionArnTemplateParameters();

        return permissionArnTemplateParametersResult;
    }

} // End Of Class

public static class InnerResourceSharePermissionArnTemplateParametersFactoryExtensions
{
}
