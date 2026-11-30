using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuModel
	{
		public ReactiveList<string> MenuItems;

		public Property<string> Filter;

		public Property<string> SelectedItem;

		public ReactiveList<string> FilteredMenuItems;

		public Property<bool> IsFocused;

		public Trigger CloseDropMenuTrigger;
	}
}
