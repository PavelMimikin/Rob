using System;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.ExitScreen
{
	public class ErrorScreenView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _description;

		[SerializeField]
		private TextMeshProUGUI _copiedStatusObject;

		private string _copyText;

		private InputAction _submitInputAction;

		private Action _submitAction;

		private bool _isTriggered;

		[field: SerializeField]
		public ClickButtonView ButtonView { get; private set; }

		[field: SerializeField]
		public ClickButtonView CopyTextButton { get; private set; }

		public void Show(string error, string copyText, InputAction submitInputAction, Action submitAction)
		{
		}

		public void Show(InputAction submitInputAction, Action submitAction)
		{
		}

		public void Hide()
		{
		}

		private void Update()
		{
		}
	}
}
