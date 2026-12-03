namespace Tourmate.Platform.TourManagement.Interfaces.Rest.Resources;

public record AddCheckpointResource(string Name, double Xaxis, double Yaxis,  int Order, string Description);