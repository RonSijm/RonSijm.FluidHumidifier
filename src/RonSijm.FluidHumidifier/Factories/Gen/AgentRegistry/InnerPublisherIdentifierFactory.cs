// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AgentRegistry;

public class InnerPublisherIdentifierFactory(Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> factoryAction = null) : SubResourceFactory<Humidifier.AgentRegistry.PublisherTypes.Identifier>
{

    protected override Humidifier.AgentRegistry.PublisherTypes.Identifier Create()
    {
        var identifierResult = CreateIdentifier();
        factoryAction?.Invoke(identifierResult);

        return identifierResult;
    }

    private Humidifier.AgentRegistry.PublisherTypes.Identifier CreateIdentifier()
    {
        var identifierResult = new Humidifier.AgentRegistry.PublisherTypes.Identifier();

        return identifierResult;
    }

} // End Of Class

public static class InnerPublisherIdentifierFactoryExtensions
{
}
