using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;

namespace Game.Targets
{
	public class CompositeTargetProvider : ITargetProvider
	{
		private readonly List<ITargetAction> _actions;

		[CompilerGenerated]
		private readonly List<ITargetProvider> _003CProviders_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ReadOnly.List<ITargetAction> _003CActions_003Ek__BackingField;

		public List<ITargetProvider> Providers
		{
			[CompilerGenerated]
			get
			{
				return _003CProviders_003Ek__BackingField;
			}
		}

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

		public bool IsCashWithdrawalTargetProviderCrutch
		{
			get
			{
				return false;
			}
		}

		public bool IsUnlockContainerProviderCrutch
		{
			get
			{
				return false;
			}
		}

		internal CompositeTargetProvider()
		{
		}

		public void UpdateTarget()
		{
		}
	}
}
