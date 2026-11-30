using System;
using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class AvailableTargetActionItem : ITargetActionItem
	{
		[CompilerGenerated]
		private readonly LocalizedString _003CHint_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Action _003CAction_003Ek__BackingField;

		public LocalizedString Hint
		{
			[CompilerGenerated]
			get
			{
				return _003CHint_003Ek__BackingField;
			}
		}

		public Action Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public string Pictogram { get; set; }

		public bool IsHintActive
		{
			get
			{
				return false;
			}
		}

		public AvailableTargetActionItem(LocalizedString hint, Action action, string pictogram = "")
		{
		}
	}
}
