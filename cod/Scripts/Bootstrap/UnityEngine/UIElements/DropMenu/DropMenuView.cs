using System.Runtime.CompilerServices;
using Common.ReactCore;

namespace UnityEngine.UIElements.DropMenu
{
	public class DropMenuView : VisualElement
	{
		private readonly VisualElement _targetView;

		public static readonly string ussClassName;

		public static readonly string scrollViewUssClassName;

		public static readonly string scrollRightAnchorViewUssClassName;

		public static readonly string scrollBottomAnchorViewUssClassName;

		private readonly IController[] _controllers;

		private readonly DropMenuModel _model;

		private readonly DropMenuFocusController _focusController;

		[CompilerGenerated]
		private readonly ScrollView _003CScrollView_003Ek__BackingField;

		public ReactiveList<string> MenuItems
		{
			get
			{
				return null;
			}
		}

		public ScrollView ScrollView
		{
			[CompilerGenerated]
			get
			{
				return _003CScrollView_003Ek__BackingField;
			}
		}

		public DropMenuView(TextInputBaseField<string> targetView)
		{
		}

		private DropMenuView(VisualElement targetView)
		{
		}

		private void OnCloseDropMenuTriggerCall()
		{
		}

		private void OnAttachTarget(AttachToPanelEvent evt)
		{
		}

		private void OnDetachTarget(DetachFromPanelEvent evt)
		{
		}

		private void OnIsFocusedChanged(bool oldvalue, bool newvalue)
		{
		}

		private void Activate()
		{
		}

		private void Deactivate()
		{
		}
	}
}
