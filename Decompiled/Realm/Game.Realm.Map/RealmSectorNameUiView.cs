using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Realm.Map;

public class RealmSectorNameUiView : MonoBehaviour
{
	public enum ClanType
	{
		HasNoClan,
		HasClan
	}

	public enum ZoneType
	{
		Sector,
		Location
	}

	[field: SerializeField]
	public EnumStateElement<ZoneType> ZoneState { get; private set; }

	[field: SerializeField]
	public StateElementBase TierState { get; private set; }

	[field: SerializeField]
	public LocalizeStringEvent SectorName { get; private set; }

	[field: SerializeField]
	public TextLabel<LocalizedString> LocationName { get; private set; }

	[field: SerializeField]
	public ImageView Emblem { get; private set; }

	[field: SerializeField]
	public EnumStateElement<ClanType> ClanState { get; private set; }
}
