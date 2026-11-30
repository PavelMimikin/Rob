using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Framework.Replication.Data.ReferenceMap;
using Framework.Replication.Data.Set;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.Data.Vehicle
{
	public class PlayerVehiclesData : CompositeData
	{
		[CompilerGenerated]
		private readonly SetData<CarDescription> _003COwnedCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly SetData<HelicopterDescription> _003COwnedHelicopters_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<CarSlotDescription, IPrimitiveData<CarDescription>> _003CSelectedCars_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<HelicopterDescription>> _003CSelectedHelicopters_003Ek__BackingField;

		public SetData<CarDescription> OwnedCars
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedCars_003Ek__BackingField;
			}
		}

		public SetData<HelicopterDescription> OwnedHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003COwnedHelicopters_003Ek__BackingField;
			}
		}

		public ReferenceMapData<CarSlotDescription, IPrimitiveData<CarDescription>> SelectedCars
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedCars_003Ek__BackingField;
			}
		}

		public ReferenceMapData<HelicopterSlotDescription, IPrimitiveData<HelicopterDescription>> SelectedHelicopters
		{
			[CompilerGenerated]
			get
			{
				return _003CSelectedHelicopters_003Ek__BackingField;
			}
		}
	}
}
