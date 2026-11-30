using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using Models.Models.VehicleSpawnerPoints;
using Models.References.Location;
using Models.References.Vehicle;

namespace Models.Models.VehicleSpawner
{
	public class VehicleSpawnerModel
	{
		[CompilerGenerated]
		private readonly int _003CEntityId_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleTypeDescription _003CVehicleType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly VehicleSpawnerPointsModel _003CVehicleSpawnerPoints_003Ek__BackingField;

		public int EntityId
		{
			[CompilerGenerated]
			get
			{
				return _003CEntityId_003Ek__BackingField;
			}
		}

		public VehicleTypeDescription VehicleType
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleType_003Ek__BackingField;
			}
		}

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				return _003CPosition_003Ek__BackingField;
			}
		}

		public VehicleSpawnerPointsModel VehicleSpawnerPoints
		{
			[CompilerGenerated]
			get
			{
				return _003CVehicleSpawnerPoints_003Ek__BackingField;
			}
		}

		public VehicleSpawnerModel(int entityId, VehicleTypeDescription vehicleType, Vector3 position, IReadOnlyList<OrientedPoint> pointsTransforms)
		{
		}
	}
}
