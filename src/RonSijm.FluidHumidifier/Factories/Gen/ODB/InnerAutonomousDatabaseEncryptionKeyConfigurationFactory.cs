// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseEncryptionKeyConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration>
{

    internal InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory AwsEncryptionKeyFactory { get; set; }

    protected override Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration Create()
    {
        var encryptionKeyConfigurationResult = CreateEncryptionKeyConfiguration();
        factoryAction?.Invoke(encryptionKeyConfigurationResult);

        return encryptionKeyConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration CreateEncryptionKeyConfiguration()
    {
        var encryptionKeyConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration();

        return encryptionKeyConfigurationResult;
    }
    public override void CreateChildren(Humidifier.ODB.AutonomousDatabaseTypes.EncryptionKeyConfiguration result)
    {
        base.CreateChildren(result);

        result.AwsEncryptionKey ??= AwsEncryptionKeyFactory?.Build();
    }

} // End Of Class

public static class InnerAutonomousDatabaseEncryptionKeyConfigurationFactoryExtensions
{
    public static CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey(this InnerAutonomousDatabaseEncryptionKeyConfigurationFactory parentFactory, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null)
    {
        parentFactory.AwsEncryptionKeyFactory = new InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AwsEncryptionKeyFactory);
    }

    public static CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1>(this CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1>(this CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2>(this CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2>(this CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2>(this CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2, T3, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3>(this CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2, T3, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3>(this CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T3, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3>(this CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T3> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2, T3, T4, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3, T4>(this CombinedResult<InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2, T3, T4, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3, T4>(this CombinedResult<T1, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T3, T4, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T4, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, T4> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory, InnerAutonomousDatabaseAwsEncryptionKeyConfigurationFactory> WithAwsEncryptionKey<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAutonomousDatabaseEncryptionKeyConfigurationFactory> combinedResult, Action<Humidifier.ODB.AutonomousDatabaseTypes.AwsEncryptionKeyConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAwsEncryptionKey(combinedResult.T5, subFactoryAction).T2);
}
