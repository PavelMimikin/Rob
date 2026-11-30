using System.Runtime.CompilerServices;
using Game.Locations.BuildingDifficulty;
using UnityEngine;

namespace Game.Battle.Map
{
	public class BuildingPartyMapMarkerModel : BuildingMapMarkerModel, IPartyMapMarkerModel
	{
		[CompilerGenerated]
		private readonly int _003CPartyIndex_003Ek__BackingField;

		public int PartyIndex
		{
			[CompilerGenerated]
			get
			{
				return _003CPartyIndex_003Ek__BackingField;
			}
		}

		public BuildingPartyMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector, int partyIndex)
			: base(default(Vector3), default(Vector3), null, MapMarkerType.Player, null, null)
		{
		}//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)

	}
}
