using UnityEngine;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.UI.Quests
{
	public class QuestTouchGroupButton : MonoBehaviour
	{
		private const int OpenState = 0;

		private const int CloseState = 1;

		[SerializeField]
		private GameObject[] _groupContainer;

		[SerializeField]
		private StateGroup _stateGroup;

		[SerializeField]
		private Button _activatorButton;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnSwitch()
		{
		}

		public void SetActive(bool active)
		{
		}

		private void OpenContainers()
		{
		}
	}
}
