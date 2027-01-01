// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RAM;

public class PermissionAssociationFactory(string resourceName = null, Action<Humidifier.RAM.PermissionAssociation> factoryAction = null) : ResourceFactory<Humidifier.RAM.PermissionAssociation>(resourceName)
{

    internal List<InnerPermissionAssociationPermissionTemplateParameterFactory> PermissionTemplateParametersFactories { get; set; } = [];

    protected override Humidifier.RAM.PermissionAssociation Create()
    {
        var permissionAssociationResult = CreatePermissionAssociation();
        factoryAction?.Invoke(permissionAssociationResult);

        return permissionAssociationResult;
    }

    private Humidifier.RAM.PermissionAssociation CreatePermissionAssociation()
    {
        var permissionAssociationResult = new Humidifier.RAM.PermissionAssociation
        {
            GivenName = InputResourceName,
        };

        return permissionAssociationResult;
    }
    public override void CreateChildren(Humidifier.RAM.PermissionAssociation result)
    {
        base.CreateChildren(result);

        result.PermissionTemplateParameters = PermissionTemplateParametersFactories.Any() ? PermissionTemplateParametersFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class PermissionAssociationFactoryExtensions
{
    public static CombinedResult<PermissionAssociationFactory, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters(this PermissionAssociationFactory parentFactory, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null)
    {
        var factory = new InnerPermissionAssociationPermissionTemplateParameterFactory(subFactoryAction);
        parentFactory.PermissionTemplateParametersFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<PermissionAssociationFactory, T1, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1>(this CombinedResult<PermissionAssociationFactory, T1> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionAssociationFactory, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1>(this CombinedResult<T1, PermissionAssociationFactory> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PermissionAssociationFactory, T1, T2, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<PermissionAssociationFactory, T1, T2> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionAssociationFactory, T2, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<T1, PermissionAssociationFactory, T2> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionAssociationFactory, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2>(this CombinedResult<T1, T2, PermissionAssociationFactory> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PermissionAssociationFactory, T1, T2, T3, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<PermissionAssociationFactory, T1, T2, T3> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionAssociationFactory, T2, T3, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, PermissionAssociationFactory, T2, T3> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionAssociationFactory, T3, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, T2, PermissionAssociationFactory, T3> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PermissionAssociationFactory, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3>(this CombinedResult<T1, T2, T3, PermissionAssociationFactory> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PermissionAssociationFactory, T1, T2, T3, T4, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<PermissionAssociationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PermissionAssociationFactory, T2, T3, T4, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, PermissionAssociationFactory, T2, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PermissionAssociationFactory, T3, T4, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, PermissionAssociationFactory, T3, T4> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PermissionAssociationFactory, T4, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PermissionAssociationFactory, T4> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PermissionAssociationFactory, InnerPermissionAssociationPermissionTemplateParameterFactory> WithPermissionTemplateParameters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PermissionAssociationFactory> combinedResult, Action<Humidifier.RAM.PermissionAssociationTypes.PermissionTemplateParameter> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPermissionTemplateParameters(combinedResult.T5, subFactoryAction).T2);
}
