using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Realm.Map.InfoPanel.View.Module
{
	public class RealmInfoProtectView : MonoBehaviour
	{
		public enum ProtectorState
		{
			HasNoClan = 0,
			HasClan = 1
		}

		public enum ActiveState
		{
			Active = 0,
			Inactive = 1
		}

		[SerializeField]
		private StateGroup _protectorStateGroup;

		[field: SerializeField]
		public TextLabel<string, string> NameWithTag { get; private set; }

		[field: SerializeField]
		public ClickButtonView BetButton { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent BetButtonText { get; private set; }

		[field: SerializeField]
		public EnumStateElement<ActiveState> IsActiveState { get; private set; }

		[field: SerializeField]
		public ImageView Emblem { get; private set; }

		public void SetState(ProtectorState protectorState)
		{
		}

		public void SetActive(bool value)
		{
		}
	}
}
