using System;
using System.Runtime.CompilerServices;
using Game.Global.Notification;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class TargetActionWithNotificationItem : ITargetActionItem
	{
		private readonly Action _validAction;

		private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction;

		private LocalizedString _invalidNotification;

		[CompilerGenerated]
		private readonly LocalizedString _003CHint_003Ek__BackingField;

		public Action Action
		{
			get
			{
				return null;
			}
		}

		public LocalizedString Hint
		{
			[CompilerGenerated]
			get
			{
				return _003CHint_003Ek__BackingField;
			}
		}

		public string Pictogram { get; set; }

		public bool IsHintActive { get; private set; }

		public TargetActionWithNotificationItem(LocalizedString hint, string pictogram, Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction)
		{
		}

		public TargetActionWithNotificationItem(LocalizedString hint, Action validAction, Action<LocalizedString, PersonalNotificationActionIds> invalidAction)
		{
		}

		private void InvokeInvalid()
		{
		}

		public void Validate(LocalizedString invalidNotification, bool isHintActive)
		{
		}

		public void Validate(LocalizedString invalidNotification)
		{
		}
	}
}
