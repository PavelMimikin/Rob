using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Ui
{
	public class TouchVoiceChatButtonView : MonoBehaviour
	{
		[field: SerializeField]
		[field: EnumInfo(typeof(VoiceChatButtonState))]
		public EnumStateElement<VoiceChatButtonState> ButtonStateGroup { get; private set; }
	}
}
