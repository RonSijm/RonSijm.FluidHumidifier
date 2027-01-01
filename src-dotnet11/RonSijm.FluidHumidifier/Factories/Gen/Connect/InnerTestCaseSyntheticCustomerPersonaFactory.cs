// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerTestCaseSyntheticCustomerPersonaFactory(Action<Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona> factoryAction = null) : SubResourceFactory<Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona>
{

    protected override Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona Create()
    {
        var syntheticCustomerPersonaResult = CreateSyntheticCustomerPersona();
        factoryAction?.Invoke(syntheticCustomerPersonaResult);

        return syntheticCustomerPersonaResult;
    }

    private Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona CreateSyntheticCustomerPersona()
    {
        var syntheticCustomerPersonaResult = new Humidifier.Connect.TestCaseTypes.SyntheticCustomerPersona();

        return syntheticCustomerPersonaResult;
    }

} // End Of Class

public static class InnerTestCaseSyntheticCustomerPersonaFactoryExtensions
{
}
