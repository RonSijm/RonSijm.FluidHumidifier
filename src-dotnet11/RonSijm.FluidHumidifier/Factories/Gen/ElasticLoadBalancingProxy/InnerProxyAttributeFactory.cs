// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingProxy;

public class InnerProxyAttributeFactory(Action<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute> factoryAction = null) : SubResourceFactory<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute>
{

    protected override Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute Create()
    {
        var attributeResult = CreateAttribute();
        factoryAction?.Invoke(attributeResult);

        return attributeResult;
    }

    private Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute CreateAttribute()
    {
        var attributeResult = new Humidifier.ElasticLoadBalancingProxy.ProxyTypes.Attribute();

        return attributeResult;
    }

} // End Of Class

public static class InnerProxyAttributeFactoryExtensions
{
}
