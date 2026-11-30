using System.Runtime.CompilerServices;
using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map
{
	public class BuildingMapMarkerModel : IBuildingMapMarkerModel, IMapMarkerModel
	{
		[CompilerGenerated]
		private readonly Vector3 _003CPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Vector3 _003CPlayerOwnMarkerPosition_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapMarkerType _003CMarkerType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingOwner _003CBuildingOwner_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BuildingProtector _003CBuildingProtector_003Ek__BackingField;

		[CompilerGenerated]
		private readonly MapBuildingDescription _003CBuildingDescription_003Ek__BackingField;

		public Vector3 Position
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPosition_003Ek__BackingField;
			}
		}

		public Vector3 PlayerOwnMarkerPosition
		{
			[CompilerGenerated]
			get
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				return _003CPlayerOwnMarkerPosition_003Ek__BackingField;
			}
		}

		public MapMarkerType MarkerType
		{
			[CompilerGenerated]
			get
			{
				return _003CMarkerType_003Ek__BackingField;
			}
		}

		public BuildingOwner BuildingOwner
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingOwner_003Ek__BackingField;
			}
		}

		public BuildingProtector BuildingProtector
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingProtector_003Ek__BackingField;
			}
		}

		public MapBuildingDescription BuildingDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CBuildingDescription_003Ek__BackingField;
			}
		}

		public BuildingMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector)
		{
		}
	}
}
