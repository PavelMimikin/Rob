using System.Collections.Generic;
using Framework.Core.Collections;

namespace Game.Targets;

public class CompositeTargetProvider : ITargetProvider
{
	private readonly List<ITargetAction> _actions;

	public List<ITargetProvider> Providers { get; }

	public int Priority => 0;

	public ReadOnly.List<ITargetAction> Actions { get; }

	public bool IsCashWithdrawalTargetProviderCrutch => false;

	public bool IsUnlockContainerProviderCrutch => false;

	internal CompositeTargetProvider()
	{
	}

	public void UpdateTarget()
	{
	}
}
