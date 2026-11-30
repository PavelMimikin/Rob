using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarUpgradesSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<byte[]> _ecu;

		private readonly IPrimitiveData<byte[]> _engineCooling;

		private readonly IPrimitiveData<byte[]> _steeringRack;

		private readonly IPrimitiveData<byte[]> _suspension;

		private readonly IPrimitiveData<byte[]> _turbocharger;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CarDescription Car
		{
			get
			{
				return null;
			}
		}

		public byte[] Ecu
		{
			get
			{
				return null;
			}
		}

		public byte[] EngineCooling
		{
			get
			{
				return null;
			}
		}

		public byte[] SteeringRack
		{
			get
			{
				return null;
			}
		}

		public byte[] Suspension
		{
			get
			{
				return null;
			}
		}

		public byte[] Turbocharger
		{
			get
			{
				return null;
			}
		}

		public CheatSetCarUpgradesSettingsOverrideMessage(CarDescription car, byte[] ecu, byte[] engineCooling, byte[] steeringRack, byte[] suspension, byte[] turbocharger)
		{
		}

		public CheatSetCarUpgradesSettingsOverrideMessage()
		{
		}
	}
}
