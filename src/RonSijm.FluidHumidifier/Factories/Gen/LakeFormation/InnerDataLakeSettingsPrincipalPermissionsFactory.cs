// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.LakeFormation;

public class InnerDataLakeSettingsPrincipalPermissionsFactory(Action<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions> factoryAction = null) : SubResourceFactory<Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions>
{

    internal InnerDataLakeSettingsDataLakePrincipalFactory PrincipalFactory { get; set; }

    protected override Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions Create()
    {
        var principalPermissionsResult = CreatePrincipalPermissions();
        factoryAction?.Invoke(principalPermissionsResult);

        return principalPermissionsResult;
    }

    private Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions CreatePrincipalPermissions()
    {
        var principalPermissionsResult = new Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions();

        return principalPermissionsResult;
    }
    public override void CreateChildren(Humidifier.LakeFormation.DataLakeSettingsTypes.PrincipalPermissions result)
    {
        base.CreateChildren(result);

        result.Principal ??= PrincipalFactory?.Build();
    }

} // End Of Class

public static class InnerDataLakeSettingsPrincipalPermissionsFactoryExtensions
{
    public static CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal(this InnerDataLakeSettingsPrincipalPermissionsFactory parentFactory, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null)
    {
        parentFactory.PrincipalFactory = new InnerDataLakeSettingsDataLakePrincipalFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PrincipalFactory);
    }

    public static CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1>(this CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrincipal(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1>(this CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrincipal(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2>(this CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2>(this CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2>(this CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2, T3, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3>(this CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2, T3, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3>(this CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2, T3> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory, T3, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3>(this CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory, T3> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDataLakeSettingsPrincipalPermissionsFactory, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDataLakeSettingsPrincipalPermissionsFactory> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2, T3, T4, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3, T4>(this CombinedResult<InnerDataLakeSettingsPrincipalPermissionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2, T3, T4, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3, T4>(this CombinedResult<T1, InnerDataLakeSettingsPrincipalPermissionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory, T3, T4, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDataLakeSettingsPrincipalPermissionsFactory, T3, T4> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDataLakeSettingsPrincipalPermissionsFactory, T4, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDataLakeSettingsPrincipalPermissionsFactory, T4> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDataLakeSettingsPrincipalPermissionsFactory, InnerDataLakeSettingsDataLakePrincipalFactory> WithPrincipal<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDataLakeSettingsPrincipalPermissionsFactory> combinedResult, Action<Humidifier.LakeFormation.DataLakeSettingsTypes.DataLakePrincipal> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrincipal(combinedResult.T5, subFactoryAction).T2);
}
