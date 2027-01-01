// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerStreamKinesisTargetDefinitionFactory(Action<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.StreamTypes.KinesisTargetDefinition>
{

    protected override Humidifier.DSQL.StreamTypes.KinesisTargetDefinition Create()
    {
        var kinesisTargetDefinitionResult = CreateKinesisTargetDefinition();
        factoryAction?.Invoke(kinesisTargetDefinitionResult);

        return kinesisTargetDefinitionResult;
    }

    private Humidifier.DSQL.StreamTypes.KinesisTargetDefinition CreateKinesisTargetDefinition()
    {
        var kinesisTargetDefinitionResult = new Humidifier.DSQL.StreamTypes.KinesisTargetDefinition();

        return kinesisTargetDefinitionResult;
    }

} // End Of Class

public static class InnerStreamKinesisTargetDefinitionFactoryExtensions
{
}
