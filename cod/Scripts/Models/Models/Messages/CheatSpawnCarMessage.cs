using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;
using Models.Models.CarSpawnUpgradesInfo;
using Models.References.Car;

namespace Models.Messages
{
	public class CheatSpawnCarMessage : CheatSpawnVehicleMessage
	{
		private readonly IPrimitiveData<CarDescription> _description;

		private readonly CarUpgradesSlotsData _upgradesSlots;

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CarDescription Description
		{
			get
			{
				return null;
			}
		}

		public CarUpgradesInfo UpgradesInfo
		{
			get
			{
				return null;
			}
		}

		public unsafe CheatSpawnCarMessage(CarDescription description, [In][IsReadOnly] ref Vector3 position, [In][IsReadOnly] ref Quaternion orientation, CarUpgradesInfo upgradesInfo)
			: base(ref *(Vector3*)null, ref *(Quaternion*)null)
		{
		}

		public unsafe CheatSpawnCarMessage()
			: base(ref *(Vector3*)null, ref *(Quaternion*)null)
		{
		}

		private void AddData()
		{
		}
	}
}
