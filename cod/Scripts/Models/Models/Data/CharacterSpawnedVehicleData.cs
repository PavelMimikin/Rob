using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data
{
	public class CharacterSpawnedVehicleData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<CarDescription> _003CCar_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<HelicopterDescription> _003CHelicopter_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsRented_003Ek__BackingField;

		public IPrimitiveData<CarDescription> Car
		{
			[CompilerGenerated]
			get
			{
				return _003CCar_003Ek__BackingField;
			}
		}

		public IPrimitiveData<HelicopterDescription> Helicopter
		{
			[CompilerGenerated]
			get
			{
				return _003CHelicopter_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsRented
		{
			[CompilerGenerated]
			get
			{
				return _003CIsRented_003Ek__BackingField;
			}
		}
	}
}
