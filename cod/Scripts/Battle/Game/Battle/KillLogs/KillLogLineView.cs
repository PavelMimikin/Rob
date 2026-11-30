using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils.TweenAnimation;
using Utils.UiState;

namespace Game.Battle.KillLogs
{
	public class KillLogLineView : MonoBehaviour
	{
		[field: SerializeField]
		public TMP_Text KillerName { get; private set; }

		[field: SerializeField]
		public TMP_Text VictimName { get; private set; }

		[field: SerializeField]
		public Image Icon { get; private set; }

		[field: SerializeField]
		public Image KnockedIcon { get; private set; }

		[field: SerializeField]
		public TweenSequence TweenSequence { get; private set; }

		[field: SerializeField]
		public EnumStateElement<KillLogIconSize> SizeStateGroup { get; private set; }
	}
}
