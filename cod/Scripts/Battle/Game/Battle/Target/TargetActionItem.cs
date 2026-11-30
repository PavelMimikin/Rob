using System;
using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class TargetActionItem : ITargetActionItem
	{
		private readonly Action _validAction;

		private readonly Action _invalidAction;

		private readonly Func<bool> _isValid;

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

		public bool IsHintActive
		{
			get
			{
				return false;
			}
		}

		public TargetActionItem(LocalizedString hint, Action validAction, Action invalidAction, Func<bool> isValid)
		{
		}

		public TargetActionItem(LocalizedString hint, string pictogram, Action validAction, Action invalidAction, Func<bool> isValid)
		{
		}
	}
}
