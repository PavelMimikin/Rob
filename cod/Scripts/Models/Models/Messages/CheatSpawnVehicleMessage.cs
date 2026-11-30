using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages
{
	public abstract class CheatSpawnVehicleMessage : Message
	{
		private readonly IPrimitiveData<float> _positionX;

		private readonly IPrimitiveData<float> _positionY;

		private readonly IPrimitiveData<float> _positionZ;

		private readonly IPrimitiveData<float> _orientationX;

		private readonly IPrimitiveData<float> _orientationY;

		private readonly IPrimitiveData<float> _orientationZ;

		private readonly IPrimitiveData<float> _orientationW;

		public Vector3 Position
		{
			get
			{
				return default(Vector3);
			}
		}

		public Quaternion Orientation
		{
			get
			{
				return default(Quaternion);
			}
		}

		protected CheatSpawnVehicleMessage([In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
		{
		}

		protected CheatSpawnVehicleMessage()
		{
		}
	}
}
