using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Radio;

namespace Models.Messages;

public class ChangeVehicleRadioStationMessage : Message
{
	private readonly IPrimitiveData<RadioStationDescription> _radioStation;

	public RadioStationDescription RadioStation => null;

	public override string Type => null;

	public ChangeVehicleRadioStationMessage(RadioStationDescription radioStation)
	{
	}

	public ChangeVehicleRadioStationMessage()
	{
	}
}
