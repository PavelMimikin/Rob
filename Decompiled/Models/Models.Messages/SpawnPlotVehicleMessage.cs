namespace Models.Messages;

public class SpawnPlotVehicleMessage : SpawnVehicleMessage
{
	public override string Type => null;

	public SpawnPlotVehicleMessage(int entityId)
		: base(0)
	{
	}

	public SpawnPlotVehicleMessage()
		: base(0)
	{
	}
}
