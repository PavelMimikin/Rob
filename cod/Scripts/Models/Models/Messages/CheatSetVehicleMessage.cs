using System.Numerics;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public class CheatSetVehicleMessage : Message
	{
		private readonly IPrimitiveData<bool> _setPositionAndOrientation;

		private readonly IPrimitiveData<float> _positionX;

		private readonly IPrimitiveData<float> _positionY;

		private readonly IPrimitiveData<float> _positionZ;

		private readonly IPrimitiveData<float> _rotationEulerX;

		private readonly IPrimitiveData<float> _rotationEulerY;

		private readonly IPrimitiveData<float> _rotationEulerZ;

		private readonly IPrimitiveData<bool> _useLocalVelocities;

		private readonly IPrimitiveData<bool> _setLinearVelocity;

		private readonly IPrimitiveData<float> _linearVelocityX;

		private readonly IPrimitiveData<float> _linearVelocityY;

		private readonly IPrimitiveData<float> _linearVelocityZ;

		private readonly IPrimitiveData<bool> _setAngularVelocity;

		private readonly IPrimitiveData<float> _angularVelocityX;

		private readonly IPrimitiveData<float> _angularVelocityY;

		private readonly IPrimitiveData<float> _angularVelocityZ;

		private readonly IPrimitiveData<bool> _setForce;

		private readonly IPrimitiveData<float> _forceLocalArmX;

		private readonly IPrimitiveData<float> _forceLocalArmY;

		private readonly IPrimitiveData<float> _forceLocalArmZ;

		private readonly IPrimitiveData<float> _forceLocalX;

		private readonly IPrimitiveData<float> _forceLocalY;

		private readonly IPrimitiveData<float> _forceLocalZ;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public bool SetPositionAndOrientation
		{
			get
			{
				return false;
			}
		}

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 EulerRotation
		{
			get
			{
				return default(Vector3);
			}
		}

		public bool UseLocalVelocities
		{
			get
			{
				return false;
			}
		}

		public bool SetLinearVelocity
		{
			get
			{
				return false;
			}
		}

		public Vector3 LinearVelocity
		{
			get
			{
				return default(Vector3);
			}
		}

		public bool SetAngularVelocity
		{
			get
			{
				return false;
			}
		}

		public Vector3 AngularVelocity
		{
			get
			{
				return default(Vector3);
			}
		}

		public bool SetForce
		{
			get
			{
				return false;
			}
		}

		public Vector3 ForceLocalArm
		{
			get
			{
				return default(Vector3);
			}
		}

		public Vector3 ForceLocal
		{
			get
			{
				return default(Vector3);
			}
		}

		public CheatSetVehicleMessage(bool setPositionAndOrientation, float positionX, float positionY, float positionZ, float rotationEulerX, float rotationEulerY, float rotationEulerZ, bool useLocalVelocities, bool setLinearVelocity, float linearVelocityX, float linearVelocityY, float linearVelocityZ, bool setAngularVelocity, float angularVelocityX, float angularVelocityY, float angularVelocityZ, bool setForce, float forceLocalArmX, float forceLocalArmY, float forceLocalArmZ, float forceLocalX, float forceLocalY, float forceLocalZ)
		{
		}

		public CheatSetVehicleMessage()
		{
		}
	}
}
