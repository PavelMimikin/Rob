using System;
using System.Collections.Generic;
using Game.Global.Settings;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Utils.UiState;

namespace Game.Global.UI
{
	public class InputTextView : MonoBehaviour
	{
		private enum StateEnum
		{
			Letter = 0,
			Icon = 1,
			LetterHold = 2,
			IconHold = 3,
			Empty = 4
		}

		[Serializable]
		public class IconHint
		{
			[SerializeField]
			public string InputControlPath;

			[SerializeField]
			public Sprite Icon;
		}

		[Serializable]
		public class ActionIconHint
		{
			[SerializeField]
			public InputActionsContainer.InputBattleActionsType Type;

			[SerializeField]
			public Sprite Icon;
		}

		[SerializeField]
		private int _longTextLength;

		[SerializeField]
		private int _shortTextFontSize;

		[SerializeField]
		private int _longTextFontSize;

		[SerializeField]
		private InputActionsContainer.InputBattleActionsType _actionType;

		[SerializeField]
		private int _bindingIndex;

		[SerializeField]
		private int _alternativeBindingIndex;

		[SerializeField]
		private TMP_Text _text;

		[SerializeField]
		private Image _iconImage;

		[SerializeField]
		private StateGroup _state;

		[SerializeField]
		private List<IconHint> _inputIcons;

		[SerializeField]
		private List<ActionIconHint> _actionIcons;

		private InputAction _inputAction;

		private string _oldBindingPath;

		private bool _oldIsHold;

		private readonly Dictionary<string, Sprite> _inputIconCache;

		private readonly Dictionary<InputActionsContainer.InputBattleActionsType, Sprite> _actionIconCache;

		public void SetupAction(InputAction action)
		{
		}

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void InputBindsChanged()
		{
		}
	}
}
