// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerStorageLensStorageLensScopeFactory(Action<Humidifier.S3Tables.StorageLensTypes.StorageLensScope> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.StorageLensTypes.StorageLensScope>
{

    protected override Humidifier.S3Tables.StorageLensTypes.StorageLensScope Create()
    {
        var storageLensScopeResult = CreateStorageLensScope();
        factoryAction?.Invoke(storageLensScopeResult);

        return storageLensScopeResult;
    }

    private Humidifier.S3Tables.StorageLensTypes.StorageLensScope CreateStorageLensScope()
    {
        var storageLensScopeResult = new Humidifier.S3Tables.StorageLensTypes.StorageLensScope();

        return storageLensScopeResult;
    }

} // End Of Class

public static class InnerStorageLensStorageLensScopeFactoryExtensions
{
}
