using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class WrapperTargetActionItem : ITargetActionItem
	{
		private readonly TargetAction _targetAction;

		public Action Action
		{
			get
			{
				return null;
			}
		}

		public LocalizedString Hint
		{
			get
			{
				return null;
			}
		}

		public string Pictogram
		{
			get
			{
				return null;
			}
		}

		public bool IsHintActive
		{
			get
			{
				return false;
			}
		}

		public WrapperTargetActionItem(TargetAction targetAction)
		{
		}
	}
}
