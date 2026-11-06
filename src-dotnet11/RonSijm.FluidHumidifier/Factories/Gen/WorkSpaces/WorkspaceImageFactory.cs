// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.WorkSpaces;

public class WorkspaceImageFactory(string resourceName = null, Action<Humidifier.WorkSpaces.WorkspaceImage> factoryAction = null) : ResourceFactory<Humidifier.WorkSpaces.WorkspaceImage>(resourceName)
{

    protected override Humidifier.WorkSpaces.WorkspaceImage Create()
    {
        var workspaceImageResult = CreateWorkspaceImage();
        factoryAction?.Invoke(workspaceImageResult);

        return workspaceImageResult;
    }

    private Humidifier.WorkSpaces.WorkspaceImage CreateWorkspaceImage()
    {
        var workspaceImageResult = new Humidifier.WorkSpaces.WorkspaceImage
        {
            GivenName = InputResourceName,
        };

        return workspaceImageResult;
    }

} // End Of Class

public static class WorkspaceImageFactoryExtensions
{
}
