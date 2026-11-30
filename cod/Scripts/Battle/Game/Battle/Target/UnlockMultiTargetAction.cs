using System;
using System.Runtime.CompilerServices;
using Game.Global.Notification;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class UnlockMultiTargetAction : IMultiTargetAction, ITargetAction
	{
		private readonly int _validPriority;

		private readonly int _invalidPriority;

		private readonly Action<LocalizedString, PersonalNotificationActionIds> _invalidAction;

		private readonly TargetModel _targetModel;

		[CompilerGenerated]
		private readonly LocalizedString _003CInvalidDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ITargetActionItems _003CItems_003Ek__BackingField;

		public LocalizedString InvalidDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInvalidDescription_003Ek__BackingField;
			}
		}

		public int Priority { get; set; }

		public bool IsValid { get; private set; }

		public ITargetActionItems Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public LocalizedString InvalidNotification { get; private set; }

		public Action Action
		{
			get
			{
				return null;
			}
		}

		public UnlockMultiTargetAction(TargetActionPriority validPriority, TargetActionPriority invalidPriority, Action<LocalizedString, PersonalNotificationActionIds> invalidAction, LocalizedString invalidDescription, TargetModel targetModel, UnlockTargetActionItems unlockTargetActionItems)
		{
		}

		public void Valid()
		{
		}

		public void Invalid(LocalizedString invalidNotification)
		{
		}
	}
}
