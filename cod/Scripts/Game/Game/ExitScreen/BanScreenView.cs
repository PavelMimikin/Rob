using Game.Global;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.ExitScreen
{
	public class BanScreenView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _description;

		private InputAction _exitAction;

		private EndGameModel _endGameModel;

		private string _gameSupportUrl;

		[field: SerializeField]
		public ClickButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView SupportButton { get; private set; }

		public void Show(string error, string gameSupportUrl, InputAction exitAction, EndGameModel endGameModel)
		{
		}

		private void Update()
		{
		}
	}
}
