using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Clan.ClanSettings
{
	public class ClanSettingsDialogView : MonoBehaviour
	{
		public enum State
		{
			Create = 0,
			Edit = 1
		}

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private StateElementBase _isCreatingState;

		[field: SerializeField]
		public ClanEmblemView Emblem { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }

		[field: Header("Pages")]
		[field: SerializeField]
		public int EmblemsPerPage { get; private set; }

		[field: SerializeField]
		public Transform EmblemsContent { get; private set; }

		[field: SerializeField]
		public CompositeButtonView NextPage { get; private set; }

		[field: SerializeField]
		public CompositeButtonView PrevPage { get; private set; }

		[field: SerializeField]
		public TextLabel<int, int> SelectedPageIndicator { get; private set; }

		[field: Header("Form")]
		[field: SerializeField]
		public InputFieldWithErrorView Name { get; private set; }

		[field: SerializeField]
		public InputFieldWithLimitCounterView NameLimit { get; private set; }

		[field: SerializeField]
		public InputFieldWithErrorView Tag { get; private set; }

		[field: SerializeField]
		public InputFieldWithLimitCounterView TagLimit { get; private set; }

		[field: SerializeField]
		public InputFieldWithErrorView Description { get; private set; }

		[field: SerializeField]
		public InputFieldWithLimitCounterView DescriptionLimit { get; private set; }

		[field: SerializeField]
		public DropdownView Language { get; private set; }

		[field: SerializeField]
		public DropdownView InviteType { get; private set; }

		[field: Header("Create & Edit")]
		[field: SerializeField]
		public CompositeButtonView CreateAndEdit { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent ButtonText { get; private set; }

		[field: SerializeField]
		public ColorStyleViewDescription CreateCountStyle { get; private set; }

		public void SetState(State state)
		{
		}

		public void SetIsCreating(bool value)
		{
		}
	}
}
