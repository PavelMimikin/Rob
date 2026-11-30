using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Utils.UiState;

namespace UI
{
	public class DropdownView : MonoBehaviour
	{
		private enum DropdownState
		{
			Folded = 0,
			Expanded = 1
		}

		private const int _emptyIndex = -1;

		private int _cacheIndex;

		[SerializeField]
		[EnumInfo(typeof(DropdownState))]
		private EnumStateElement<DropdownState> _dropdownState;

		[SerializeField]
		private bool _isPlayClickSound;

		[SerializeField]
		private bool _isPlayHoverSound;

		private int _index;

		private bool _wasHovered;

		private bool _isExpanded;

		private bool _isClicked;

		private readonly List<PointerButtonView> _options;

		[field: SerializeField]
		public TMP_Dropdown Dropdown { get; private set; }

		[field: SerializeField]
		public PointerButtonView Button { get; private set; }

		private void Update()
		{
		}

		public void UpdateTextInDropdown()
		{
		}

		public int FindHoverIndex()
		{
			return 0;
		}

		private bool ConsumeClicked(PointerButtonView view)
		{
			return false;
		}

		public bool ConsumeClicked()
		{
			return false;
		}
	}
}
