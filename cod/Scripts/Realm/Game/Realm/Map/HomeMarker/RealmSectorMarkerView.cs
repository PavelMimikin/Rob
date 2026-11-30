using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Realm.Map.HomeMarker
{
	public class RealmSectorMarkerView : MonoBehaviour
	{
		public enum HasClanState
		{
			HasClan = 0,
			HasNoClan = 1
		}

		public enum BurningState
		{
			Default = 0,
			Burned = 1
		}

		[SerializeField]
		private LocalizeStringEvent _name;

		[SerializeField]
		public TweenGroup DetailAnimation;

		[field: SerializeField]
		public EnumStateElement<HasClanState> State { get; private set; }

		[field: SerializeField]
		public EnumStateElement<BurningState> Burn { get; private set; }

		[field: SerializeField]
		public ImageView Emblem { get; private set; }

		[field: SerializeField]
		public TextLabel<int> Tier { get; private set; }

		public void SetText(LocalizedString name)
		{
		}
	}
}
