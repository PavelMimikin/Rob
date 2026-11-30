using System;
using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
	public class AvailableTargetAction : ITargetAction
	{
		public readonly LocalizedString Tip;

		[CompilerGenerated]
		private readonly Action _003CAction_003Ek__BackingField;

		public Action Action
		{
			[CompilerGenerated]
			get
			{
				return _003CAction_003Ek__BackingField;
			}
		}

		public int Priority { get; set; }

		public string Pictogram { get; private set; }

		public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, string pictogram)
		{
		}

		public AvailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority)
		{
		}
	}
}
