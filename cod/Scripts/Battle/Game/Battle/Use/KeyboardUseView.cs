using UnityEngine;
using Utils.UiState;

namespace Game.Battle.Use
{
	public class KeyboardUseView : UseView
	{
		private int _selectedIndex;

		[field: Header("Keyboard")]
		[field: SerializeField]
		public StateGameObject MouseScrollView { get; set; }

		public void SetSelectedAction(int index)
		{
		}

		private void UpdateSelection()
		{
		}

		protected override void OnHintsCountChanged()
		{
		}
	}
}
