using Game.Battle.Ui;
using UI;
using UnityEngine;
using Utils.UiState;

namespace Game.Battle.EntityModel.Player
{
	public class TouchMemberPanelView : MonoBehaviour
	{
		[field: SerializeField]
		public HealthBarView PlayerHpBar { get; private set; }

		[field: SerializeField]
		public RegenerationBarView RegenerationBarView { get; private set; }

		[field: SerializeField]
		public SegmentedHealthBarView PlayerArmorBar { get; private set; }

		[field: SerializeField]
		[field: EnumInfo(typeof(VoiceChatStatus))]
		public EnumStateElement<VoiceChatStatus> VoiceChatStateView { get; private set; }
	}
}
