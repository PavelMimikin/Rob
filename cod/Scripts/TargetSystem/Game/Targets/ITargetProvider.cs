using Framework.Core.Collections;

namespace Game.Targets
{
	public interface ITargetProvider
	{
		int Priority { get; }

		ReadOnly.List<ITargetAction> Actions { get; }

		bool IsCashWithdrawalTargetProviderCrutch { get; }

		bool IsUnlockContainerProviderCrutch { get; }

		void UpdateTarget();
	}
}
