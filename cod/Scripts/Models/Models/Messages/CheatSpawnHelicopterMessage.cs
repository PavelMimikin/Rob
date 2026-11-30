using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.References.Helicopter;

namespace Models.Messages
{
	public class CheatSpawnHelicopterMessage : CheatSpawnVehicleMessage
	{
		private readonly IPrimitiveData<HelicopterDescription> _description;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public HelicopterDescription Description
		{
			get
			{
				return null;
			}
		}

		public unsafe CheatSpawnHelicopterMessage(HelicopterDescription description, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation)
			: base(ref *(Vector3*)null, ref *(Quaternion*)null)
		{
		}

		public unsafe CheatSpawnHelicopterMessage()
			: base(ref *(Vector3*)null, ref *(Quaternion*)null)
		{
		}

		private void AddData()
		{
		}
	}
}
