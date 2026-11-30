using System.Runtime.CompilerServices;
using Models.Data.Vehicle;
using Models.Models.BattleEntityId;
using Models.Models.PrimitiveModel;
using Models.Models.VehicleMapTransform;
using Models.References.Vehicle;

namespace Models.Models.MapVehicle
{
	public class MapVehicleModel
	{
		[CompilerGenerated]
		private readonly BattleEntityIdModel _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleMapTransformModel _003CMapTransform_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveModel<VehicleTypeDescription> _003CVehicleType_003Ek__BackingField;

		public BattleEntityIdModel EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public VehicleMapTransformModel MapTransform
		{
			[CompilerGenerated]
			get
			{
				return _003CMapTransform_003Ek__BackingField;
			}
		}

		public IPrimitiveModel<VehicleTypeDescription> VehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleType_003Ek__BackingField;
			}
		}

		public MapVehicleModel(MapVehicleData mapVehicleData)
		{
		}
	}
}
