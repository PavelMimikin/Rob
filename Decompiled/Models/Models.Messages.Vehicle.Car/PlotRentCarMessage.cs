using Framework.Ecs.Message;
using Models.Data;

namespace Models.Messages.Vehicle.Car;

public class PlotRentCarMessage : Message
{
	private readonly BattleEntityIdData _garageEntityId;

	public int GarageEntityId => 0;

	public override string Type => null;

	public PlotRentCarMessage(int garageEntityId)
	{
	}

	public PlotRentCarMessage()
	{
	}
}
