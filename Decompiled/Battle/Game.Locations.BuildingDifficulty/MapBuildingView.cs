using System.Runtime.CompilerServices;
using Core;
using Models.References.Building;
using Models.References.ClanBattle;
using UnityEngine;

namespace Game.Locations.BuildingDifficulty;

public class MapBuildingView : MonoBehaviour
{
	[field: SerializeField]
	public MapBuildingDescription MapBuildingViewDescription { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<ClanConquestObjectTypeDescription> ClanConquestObject { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<LocationBuildingDescription> Building { get; set; }

	[field: SerializeField]
	public Vector3 MarkerTip
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}
}
