using System.Runtime.CompilerServices;
using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map
{
	public class PlotSpotMapMarkerModel : BuildingMapMarkerModel
	{
		[CompilerGenerated]
		private readonly int _003CSpotIndex_003Ek__BackingField;

		public int SpotIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CSpotIndex_003Ek__BackingField;
			}
		}

		public PlotSpotMapMarkerModel(int spotIndex, Vector3 position, Vector3 flagPlotMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector)
			: base(default(Vector3), default(Vector3), null, MapMarkerType.Player, null, null)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)

	}
}
