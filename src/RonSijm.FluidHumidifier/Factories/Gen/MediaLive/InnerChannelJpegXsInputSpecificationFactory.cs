// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaLive;

public class InnerChannelJpegXsInputSpecificationFactory(Action<Humidifier.MediaLive.ChannelTypes.JpegXsInputSpecification> factoryAction = null) : SubResourceFactory<Humidifier.MediaLive.ChannelTypes.JpegXsInputSpecification>
{

    protected override Humidifier.MediaLive.ChannelTypes.JpegXsInputSpecification Create()
    {
        var jpegXsInputSpecificationResult = CreateJpegXsInputSpecification();
        factoryAction?.Invoke(jpegXsInputSpecificationResult);

        return jpegXsInputSpecificationResult;
    }

    private Humidifier.MediaLive.ChannelTypes.JpegXsInputSpecification CreateJpegXsInputSpecification()
    {
        var jpegXsInputSpecificationResult = new Humidifier.MediaLive.ChannelTypes.JpegXsInputSpecification();

        return jpegXsInputSpecificationResult;
    }

} // End Of Class

public static class InnerChannelJpegXsInputSpecificationFactoryExtensions
{
}
