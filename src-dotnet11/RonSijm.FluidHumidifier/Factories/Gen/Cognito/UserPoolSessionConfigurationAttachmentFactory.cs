// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Cognito;

public class UserPoolSessionConfigurationAttachmentFactory(string resourceName = null, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachment> factoryAction = null) : ResourceFactory<Humidifier.Cognito.UserPoolSessionConfigurationAttachment>(resourceName)
{

    internal InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory TokenSessionFactory { get; set; }

    protected override Humidifier.Cognito.UserPoolSessionConfigurationAttachment Create()
    {
        var userPoolSessionConfigurationAttachmentResult = CreateUserPoolSessionConfigurationAttachment();
        factoryAction?.Invoke(userPoolSessionConfigurationAttachmentResult);

        return userPoolSessionConfigurationAttachmentResult;
    }

    private Humidifier.Cognito.UserPoolSessionConfigurationAttachment CreateUserPoolSessionConfigurationAttachment()
    {
        var userPoolSessionConfigurationAttachmentResult = new Humidifier.Cognito.UserPoolSessionConfigurationAttachment
        {
            GivenName = InputResourceName,
        };

        return userPoolSessionConfigurationAttachmentResult;
    }
    public override void CreateChildren(Humidifier.Cognito.UserPoolSessionConfigurationAttachment result)
    {
        base.CreateChildren(result);

        result.TokenSession ??= TokenSessionFactory?.Build();
    }

} // End Of Class

public static class UserPoolSessionConfigurationAttachmentFactoryExtensions
{
    public static CombinedResult<UserPoolSessionConfigurationAttachmentFactory, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession(this UserPoolSessionConfigurationAttachmentFactory parentFactory, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null)
    {
        parentFactory.TokenSessionFactory = new InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TokenSessionFactory);
    }

    public static CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1>(this CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, WithTokenSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1>(this CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, WithTokenSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2>(this CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2>(this CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2>(this CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2, T3, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3>(this CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2, T3, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3>(this CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2, T3> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory, T3, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3>(this CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory, T3> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolSessionConfigurationAttachmentFactory, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3>(this CombinedResult<T1, T2, T3, UserPoolSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2, T3, T4, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3, T4>(this CombinedResult<UserPoolSessionConfigurationAttachmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2, T3, T4, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3, T4>(this CombinedResult<T1, UserPoolSessionConfigurationAttachmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory, T3, T4, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, UserPoolSessionConfigurationAttachmentFactory, T3, T4> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, UserPoolSessionConfigurationAttachmentFactory, T4, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, UserPoolSessionConfigurationAttachmentFactory, T4> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, UserPoolSessionConfigurationAttachmentFactory, InnerUserPoolSessionConfigurationAttachmentTokenSessionFactory> WithTokenSession<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, UserPoolSessionConfigurationAttachmentFactory> combinedResult, Action<Humidifier.Cognito.UserPoolSessionConfigurationAttachmentTypes.TokenSession> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTokenSession(combinedResult.T5, subFactoryAction).T2);
}
