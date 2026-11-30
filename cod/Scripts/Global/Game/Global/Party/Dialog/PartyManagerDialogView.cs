using System.Collections.Generic;
using Game.Global.Clan.ClanSettings;
using Game.Global.UI;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using Utils.UiState;

namespace Game.Global.Party.Dialog
{
	public class PartyManagerDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public TMP_InputField PublicIdInputField { get; private set; }

		[field: SerializeField]
		public LocalizeStringEvent EnterPublicIdPlaceholder { get; private set; }

		[field: SerializeField]
		public StateGroup InputFiledBackgroundState { get; private set; }

		[field: SerializeField]
		public InputFieldWithErrorView TextFieldWithError { get; private set; }

		[field: SerializeField]
		public CompositeButtonView InvitePlayerButtonView { get; private set; }

		[field: SerializeField]
		public LoadingView InvitePlayerButtonLoadingView { get; private set; }

		[field: SerializeField]
		public TextLabel<string> PlayerPublicId { get; private set; }

		[field: SerializeField]
		public CompositeButtonView CopyPublicIdButtonView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView MakeLeaderButtonView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView KickPlayerButtonView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView InviteToClanButtonView { get; private set; }

		[field: SerializeField]
		public CompositeButtonView WhisperButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView AddToBlackListButton { get; private set; }

		[field: SerializeField]
		public CompositeButtonView RemoveFromBlackListButton { get; private set; }

		[field: SerializeField]
		public PointerButtonView BackgroundPointerButtonView { get; private set; }

		[field: SerializeField]
		public GameObject PlayerContextMenu { get; private set; }

		[field: SerializeField]
		public List<PartyPlayerLineView> PartyPlayerViews { get; private set; }

		public void SetInputFieldFocusedState(InputFieldWithErrorView.InputFieldState state, IText tip)
		{
		}

		public void SetContextMenuPosition(PartyPlayerLineView playerLineView)
		{
		}
	}
}
