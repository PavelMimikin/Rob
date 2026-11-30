using System;
using Game.Global.Notification;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	public class TargetAction : ITargetAction
	{
		private readonly Action _validAction;

		private readonly int _validPriority;

		private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction;

		private readonly int _invalidPriority;

		private readonly PersonalNotificationActionIds _id;

		private LocalizedString _invalidDescription;

		private bool _showInvalidDescription;

		public int Priority { get; set; }

		public LocalizedString Tip { get; set; }

		public LocalizedString InvalidDescription
		{
			get
			{
				return null;
			}
			private set
			{
			}
		}

		public string Pictogram { get; set; }

		public bool IsValid { get; private set; }

		public bool HasPointer { get; private set; }

		private LocalizedString InvalidNotification { get; set; }

		public Action Action
		{
			get
			{
				return null;
			}
		}

		public TargetAction(LocalizedString tip, Action validAction, TargetActionPriority validPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, TargetActionPriority invalidPriority, LocalizedString invalidDescription, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		public TargetAction(LocalizedString tip, Action validAction, TargetActionPriority validPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, TargetActionPriority invalidPriority, LocalizedString invalidDescription, string pictogram, PersonalNotificationActionIds id = PersonalNotificationActionIds.None)
		{
		}

		public void Valid()
		{
		}

		public void Invalid(LocalizedString invalidNotification)
		{
		}

		public void Invalid(LocalizedString invalidNotification, bool showInvalidDescription)
		{
		}

		public void Invalid(LocalizedString invalidNotification, LocalizedString invalidDescription, bool showInvalidDescription = true)
		{
		}

		public void SetPointer(bool isActive)
		{
		}

		public void Validate(LocalizedString invalidNotification, LocalizedString invalidDescription = null)
		{
		}
	}
}
