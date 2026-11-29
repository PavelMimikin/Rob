using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages;

public class CheatSetCarUpgradesSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<CarDescription> _car;

	private readonly IPrimitiveData<byte[]> _ecu;

	private readonly IPrimitiveData<byte[]> _engineCooling;

	private readonly IPrimitiveData<byte[]> _steeringRack;

	private readonly IPrimitiveData<byte[]> _suspension;

	private readonly IPrimitiveData<byte[]> _turbocharger;

	public override string Type => null;

	public CarDescription Car => null;

	public byte[] Ecu => null;

	public byte[] EngineCooling => null;

	public byte[] SteeringRack => null;

	public byte[] Suspension => null;

	public byte[] Turbocharger => null;

	public CheatSetCarUpgradesSettingsOverrideMessage(CarDescription car, byte[] ecu, byte[] engineCooling, byte[] steeringRack, byte[] suspension, byte[] turbocharger)
	{
	}

	public CheatSetCarUpgradesSettingsOverrideMessage()
	{
	}
}
