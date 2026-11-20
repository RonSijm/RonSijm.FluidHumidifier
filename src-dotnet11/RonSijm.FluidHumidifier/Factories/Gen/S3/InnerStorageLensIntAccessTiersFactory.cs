// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3;

public class InnerStorageLensIntAccessTiersFactory(Action<Humidifier.S3.StorageLensTypes.IntAccessTiers> factoryAction = null) : SubResourceFactory<Humidifier.S3.StorageLensTypes.IntAccessTiers>
{

    protected override Humidifier.S3.StorageLensTypes.IntAccessTiers Create()
    {
        var intAccessTiersResult = CreateIntAccessTiers();
        factoryAction?.Invoke(intAccessTiersResult);

        return intAccessTiersResult;
    }

    private Humidifier.S3.StorageLensTypes.IntAccessTiers CreateIntAccessTiers()
    {
        var intAccessTiersResult = new Humidifier.S3.StorageLensTypes.IntAccessTiers();

        return intAccessTiersResult;
    }

} // End Of Class

public static class InnerStorageLensIntAccessTiersFactoryExtensions
{
}
