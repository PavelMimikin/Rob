using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Game.Targets;

namespace Game.Battle.Target
{
	[Obsolete("Теперь используем TargetActionsProvider, так как TargetProvider может работать только с одним экшеном")]
	public abstract class TargetProvider : ITargetProvider
	{
		private readonly List<ITargetAction> _actions;

		[CompilerGenerated]
		private readonly ReadOnly.List<ITargetAction> _003CActions_003Ek__BackingField;

		public int Priority
		{
			get
			{
				return 0;
			}
		}

		public ReadOnly.List<ITargetAction> Actions
		{
			[CompilerGenerated]
			get
			{
				return _003CActions_003Ek__BackingField;
			}
		}

		public virtual bool IsCashWithdrawalTargetProviderCrutch
		{
			get
			{
				return false;
			}
		}

		public virtual bool IsUnlockContainerProviderCrutch
		{
			get
			{
				return false;
			}
		}

		void ITargetProvider.UpdateTarget()
		{
		}

		protected abstract ITargetAction GetTargetAction();
	}
}
