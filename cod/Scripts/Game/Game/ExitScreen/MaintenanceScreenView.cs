using System;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace Game.ExitScreen
{
	public class MaintenanceScreenView : MonoBehaviour
	{
		[SerializeField]
		private LocalizeStringEvent _title;

		[SerializeField]
		private LocalizeStringEvent _description;

		[SerializeField]
		private LocalizedString _playtestTitle;

		[SerializeField]
		private LocalizedString _playtestDescription;

		private static readonly DateTimeOffset _playtestStart;

		private InputAction _submitInputAction;

		private Action _submitAction;

		private bool _isTriggered;

		[field: SerializeField]
		public ClickButtonView ButtonView { get; private set; }

		public void Show(InputAction submitInputAction, Action submitAction)
		{
		}

		private void Update()
		{
		}
	}
}
