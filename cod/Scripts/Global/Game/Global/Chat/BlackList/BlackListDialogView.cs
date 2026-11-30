using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Global.Chat.BlackList
{
	public class BlackListDialogView : MonoBehaviour
	{
		[field: SerializeField]
		public TextLabel<int, int> CapacityLabel { get; private set; }

		[field: SerializeField]
		public RectTransform Parent { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(ChatDialogView.ListState))]
		public EnumStateElement<ChatDialogView.ListState> ListState { get; private set; }

		[field: SerializeField]
		public CompositeButtonView Close { get; private set; }
	}
}
