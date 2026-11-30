using UnityEngine.UIElements.DropMenu;

namespace UnityEngine.UIElements
{
	public abstract class FilteredField : TextField
	{
		public static readonly string ussClassName;

		public static readonly string dropdownUssClassName;

		public static readonly string inputTextUssClassName;

		public static readonly string invalidTextUssClassName;

		protected readonly TextElement _textElement;

		public readonly DropMenuView DropMenu;

		private readonly VisualElement _dropdownButton;

		protected FilteredField()
		{
		}

		protected FilteredField(string label)
		{
		}

		private void OnAttach(AttachToPanelEvent evt)
		{
		}

		private void OnDetach(DetachFromPanelEvent evt)
		{
		}

		private void OnValueChanged(ChangeEvent<string> evt)
		{
		}

		private void OnMenuItemsChanged(string obj)
		{
		}

		protected void UpdateTextElement()
		{
		}

		private void OnDropdown(ClickEvent evt)
		{
		}
	}
}
