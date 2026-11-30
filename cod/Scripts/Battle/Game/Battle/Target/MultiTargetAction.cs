using System;
using System.Runtime.CompilerServices;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target
{
	[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
	public class MultiTargetAction : IMultiTargetAction, ITargetAction
	{
		private readonly TargetModel _targetModel;

		[CompilerGenerated]
		private readonly ITargetActionItems _003CItems_003Ek__BackingField;

		public ITargetActionItems Items
		{
			[CompilerGenerated]
			get
			{
				return _003CItems_003Ek__BackingField;
			}
		}

		public int Priority { get; set; }

		public Action Action
		{
			get
			{
				return null;
			}
		}

		public LocalizedString InvalidDescription { get; set; }

		public MultiTargetAction(TargetActionPriority priority, ITargetActionItems items, TargetModel targetModel)
		{
		}

		public MultiTargetAction(ITargetActionItems items, TargetModel targetModel)
		{
		}
	}
}
