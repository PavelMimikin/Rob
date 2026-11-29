using Core;
using Models.References.Realm;
using UnityEngine;
using Utils.UiState;

namespace Game.Realm.Sectors;

public class RealmSectorRoadView : MonoBehaviour
{
	public enum RoadConquestState
	{
		Default,
		Conquest
	}

	public enum RoadZoomState
	{
		ZoomIn,
		ZoomOut
	}

	[field: SerializeField]
	public IdentifiedProperty<SectorDescription> FromSector { get; private set; }

	[field: SerializeField]
	public IdentifiedProperty<SectorDescription> ToSector { get; private set; }

	[field: SerializeField]
	public EnumStateElement<RoadConquestState> ConquestState { get; private set; }

	[field: SerializeField]
	public EnumStateElement<RoadZoomState> ZoomState { get; private set; }
}
