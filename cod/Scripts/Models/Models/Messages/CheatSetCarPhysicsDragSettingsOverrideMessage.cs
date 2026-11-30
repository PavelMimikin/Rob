using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSetCarPhysicsDragSettingsOverrideMessage : Message
	{
		private readonly IPrimitiveData<CarDescription> _car;

		private readonly IPrimitiveData<float> _notFullGroundedAngularDrag;

		private readonly IPrimitiveData<float> _fullGroundedAngularDragZ;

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

		public float NotFullGroundedAngularDrag
		{
			get
			{
				return 0f;
			}
		}

		public float FullGroundedAngularDragZ
		{
			get
			{
				return 0f;
			}
		}

		public CheatSetCarPhysicsDragSettingsOverrideMessage(CarDescription car, float notFullGroundedAngularDrag, float fullGroundedAngularDragZ)
		{
		}

		public CheatSetCarPhysicsDragSettingsOverrideMessage()
		{
		}
	}
}
