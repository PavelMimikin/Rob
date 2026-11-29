using System;
using System.Collections.Generic;
using Framework.Core.Collections;
using Game.Targets;

namespace Game.Battle.Target;

[Obsolete("Теперь используем TargetActionsProvider, так как TargetProvider может работать только с одним экшеном")]
public abstract class TargetProvider : ITargetProvider
{
	private readonly List<ITargetAction> _actions;

	public int Priority => 0;

	public ReadOnly.List<ITargetAction> Actions { get; }

	public virtual bool IsCashWithdrawalTargetProviderCrutch => false;

	public virtual bool IsUnlockContainerProviderCrutch => false;

	void ITargetProvider.UpdateTarget()
	{
	}

	protected abstract ITargetAction GetTargetAction();
}
