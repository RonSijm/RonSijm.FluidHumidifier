// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CleanRooms;

public class InnerIntermediateTablePopulationAnalysisJobParametersFactory(Action<Humidifier.CleanRooms.IntermediateTableTypes.PopulationAnalysisJobParameters> factoryAction = null) : SubResourceFactory<Humidifier.CleanRooms.IntermediateTableTypes.PopulationAnalysisJobParameters>
{

    protected override Humidifier.CleanRooms.IntermediateTableTypes.PopulationAnalysisJobParameters Create()
    {
        var populationAnalysisJobParametersResult = CreatePopulationAnalysisJobParameters();
        factoryAction?.Invoke(populationAnalysisJobParametersResult);

        return populationAnalysisJobParametersResult;
    }

    private Humidifier.CleanRooms.IntermediateTableTypes.PopulationAnalysisJobParameters CreatePopulationAnalysisJobParameters()
    {
        var populationAnalysisJobParametersResult = new Humidifier.CleanRooms.IntermediateTableTypes.PopulationAnalysisJobParameters();

        return populationAnalysisJobParametersResult;
    }

} // End Of Class

public static class InnerIntermediateTablePopulationAnalysisJobParametersFactoryExtensions
{
}
