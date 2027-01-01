// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RAM;

public class PermissionFactory(string resourceName = null, Action<Humidifier.RAM.Permission> factoryAction = null) : ResourceFactory<Humidifier.RAM.Permission>(resourceName)
{

    internal List<InnerPermissionPermissionTemplateParameterDeclarationFactory> PermissionTemplateParametersFactories { get; set; } = [];

    protected override Humidifier.RAM.Permission Create()
    {
        var permissionResult = CreatePermission();
        factoryAction?.Invoke(permissionResult);

        return permissionResult;
    }

    private Humidifier.RAM.Permission CreatePermission()
    {
        var permissionResult = new Humidifier.RAM.Permission
        {
            GivenName = InputResourceName,
        };

        return permissionResult;
    }
    public override void CreateChildren(Humidifier.RAM.Permission result)
    {
        base.CreateChildren(result);

        result.PermissionTemplateParameters = PermissionTemplateParametersFactories.Any() ? PermissionTemplateParametersFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class PermissionFactoryExtensions
{
    public static CombinedResult<PermissionFactory, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters(this PermissionFactory parentFactory, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null)
    {
        var factory = new InnerPermissionPermissionTemplateParameterDeclarationFactory(subFactoryAction);
        parentFactory.PermissionTemplateParametersFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<PermissionFactory, T1, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1>(this CombinedResult<PermissionFactory, T1> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionFactory, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1>(this CombinedResult<T1, PermissionFactory> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PermissionFactory, T1, T2, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<PermissionFactory, T1, T2> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionFactory, T2, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<T1, PermissionFactory, T2> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionFactory, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<T1, T2, PermissionFactory> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PermissionFactory, T1, T2, T3, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<PermissionFactory, T1, T2, T3> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionFactory, T2, T3, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, PermissionFactory, T2, T3> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionFactory, T3, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, T2, PermissionFactory, T3> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PermissionFactory, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, T2, T3, PermissionFactory> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PermissionFactory, T1, T2, T3, T4, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<PermissionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionFactory, T2, T3, T4, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, PermissionFactory, T2, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionFactory, T3, T4, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, PermissionFactory, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PermissionFactory, T4, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PermissionFactory, T4> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PermissionFactory, InnerPermissionPermissionTemplateParameterDeclarationFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PermissionFactory> combinedResult, Action<Humidifier.RAM.PermissionTypes.PermissionTemplateParameterDeclaration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T5, subFactoryAction).T2);
}
