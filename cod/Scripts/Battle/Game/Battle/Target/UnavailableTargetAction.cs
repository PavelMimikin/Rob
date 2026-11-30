using System;
using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("Используйте TargetAction. Класс является устаревшей реализацией экшена")]
	public class UnavailableTargetAction : ITargetAction
	{
		[CompilerGenerated]
		private readonly LocalizedString _003CTip_003Ek__BackingField;

		[CompilerGenerated]
		private readonly Action _003CAction_003Ek__BackingField;

		[CompilerGenerated]
		private readonly LocalizedString _003CInvalidDescription_003Ek__BackingField;

		public LocalizedString Tip
		{
			[CompilerGenerated]
			get
			{
				return _003CTip_003Ek__BackingField;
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

		public int Priority { get; set; }

		public LocalizedString InvalidDescription
		{
			[CompilerGenerated]
			get
			{
				return _003CInvalidDescription_003Ek__BackingField;
			}
		}

		public string Pictogram { get; set; }

		public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription, string pictogram)
		{
		}

		public UnavailableTargetAction(LocalizedString tip, Action action, TargetActionPriority priority, LocalizedString invalidDescription)
		{
		}
	}
}
