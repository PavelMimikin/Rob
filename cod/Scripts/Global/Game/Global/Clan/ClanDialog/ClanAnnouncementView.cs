using Game.Global.Clan.ClanSettings;
using TMPro;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Clan.ClanDialog
{
	public class ClanAnnouncementView : MonoBehaviour
	{
		private enum State
		{
			Default = 0,
			Edit = 1,
			Placeholder = 2
		}

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private StateGroup _editState;

		private bool _isEdit;

		private bool _isLabelEmpty;

		[field: SerializeField]
		public CompositeButtonView Edit { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Save { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Cancel { get; private set; }

		[field: SerializeField]
		public InputFieldWithLimitCounterView InputField { get; private set; }

		public void SetLabel(string label)
		{
		}

		public void SetEdit(bool value)
		{
		}

		private void UpdateState()
		{
		}
	}
}
