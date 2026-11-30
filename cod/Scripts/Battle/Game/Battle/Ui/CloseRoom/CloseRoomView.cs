using UI;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.Battle.Ui.CloseRoom
{
	public class CloseRoomView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _message;

		[field: SerializeField]
		public DateView Timer { get; private set; }

		public void SetMessage(LocalizedString localizedString)
		{
		}
	}
}
