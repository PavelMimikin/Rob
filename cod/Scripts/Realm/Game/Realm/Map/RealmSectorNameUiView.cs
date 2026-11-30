using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Realm.Map
{
	public class RealmSectorNameUiView : MonoBehaviour
	{
		public enum ClanType
		{
			HasNoClan = 0,
			HasClan = 1
		}

		public enum ZoneType
		{
			Sector = 0,
			Location = 1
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
}
