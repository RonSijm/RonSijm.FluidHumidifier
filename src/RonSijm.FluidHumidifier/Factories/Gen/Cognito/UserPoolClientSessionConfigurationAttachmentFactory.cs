// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class UserPoolClientSessionConfigurationAttachmentFactory(string resourceName = null, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment> factoryAction = null) : ResourceFactory<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment>(resourceName)
{

    internal InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory SSOSessionFactory { get; set; }

    protected override Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment Create()
    {
        var userPoolClientSessionConfigurationAttachmentResult = CreateUserPoolClientSessionConfigurationAttachment();
        factoryAction?.Invoke(userPoolClientSessionConfigurationAttachmentResult);

        return userPoolClientSessionConfigurationAttachmentResult;
    }

    private Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment CreateUserPoolClientSessionConfigurationAttachment()
    {
        var userPoolClientSessionConfigurationAttachmentResult = new Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment
        {
            GivenName = InputResourceName,
        };

        return userPoolClientSessionConfigurationAttachmentResult;
    }
    public override void CreateChildren(Humidifier.Cognito.UserPoolClientSessionConfigurationAttachment result)
    {
        base.CreateChildren(result);

        result.SSOSession ??= SSOSessionFactory?.Build();
    }

} // End Of Class

public static class UserPoolClientSessionConfigurationAttachmentFactoryExtensions
{
    public static CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession(this UserPoolClientSessionConfigurationAttachmentFactory parentFactory, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null)
    {
        parentFactory.SSOSessionFactory = new InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SSOSessionFactory);
    }

    public static CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1>(this CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, WithSSOSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1>(this CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, WithSSOSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2>(this CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2>(this CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2>(this CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2, T3, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3>(this CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2, T3, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3>(this CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory, T3, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3>(this CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory, T3> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolClientSessionConfigurationAttachmentFactory, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3>(this CombinedResult<T1, T2, T3, UserPoolClientSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2, T3, T4, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3, T4>(this CombinedResult<UserPoolClientSessionConfigurationAttachmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2, T3, T4, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3, T4>(this CombinedResult<T1, UserPoolClientSessionConfigurationAttachmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory, T3, T4, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, UserPoolClientSessionConfigurationAttachmentFactory, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolClientSessionConfigurationAttachmentFactory, T4, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, UserPoolClientSessionConfigurationAttachmentFactory, T4> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, UserPoolClientSessionConfigurationAttachmentFactory, InnerUserPoolClientSessionConfigurationAttachmentSSOSessionFactory> WithSSOSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, UserPoolClientSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolClientSessionConfigurationAttachmentTypes.SSOSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSSOSession(combinedResult.T5, subFactoryAction).T2);
}
