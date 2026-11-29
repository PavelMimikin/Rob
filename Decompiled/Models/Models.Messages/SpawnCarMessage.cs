namespace Models.Messages;

public class SpawnCarMessage : SpawnVehicleMessage
{
	public override string Type => null;

	public SpawnCarMessage(int entityId)
		: base(0)
	{
	}

	public SpawnCarMessage()
		: base(0)
	{
	}
}
