using System;
using Game.Targets;
using UnityEngine.Localization;

namespace Game.Battle.Target;

[Obsolete("ITargetProvider позволяет работать с List<ITargetActions>. Класс является устаревшей реализацией нескольких экшенов")]
public class MultiTargetAction : IMultiTargetAction, ITargetAction
{
	private readonly TargetModel _targetModel;

	public ITargetActionItems Items { get; }

	public int Priority { get; set; }

	public Action Action => null;

	public LocalizedString InvalidDescription { get; set; }

	public MultiTargetAction(TargetActionPriority priority, ITargetActionItems items, TargetModel targetModel)
	{
	}

	public MultiTargetAction(ITargetActionItems items, TargetModel targetModel)
	{
	}
}
