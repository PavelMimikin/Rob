using System.Collections.Generic;
using Framework.Core.Collections;
using Game.Targets;

namespace Game.Battle.Target;

public abstract class TargetActionsProvider : ITargetProvider
{
	private readonly List<ITargetAction> _actions;

	public int Priority => 0;

	public ReadOnly.List<ITargetAction> Actions { get; }

	public virtual bool IsCashWithdrawalTargetProviderCrutch => false;

	public virtual bool IsUnlockContainerProviderCrutch => false;

	void ITargetProvider.UpdateTarget()
	{
	}

	protected internal abstract void FillTargetActions(List<ITargetAction> actions);
}
