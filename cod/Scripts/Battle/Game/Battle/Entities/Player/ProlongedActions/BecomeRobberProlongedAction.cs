using System.Runtime.CompilerServices;
using Models.Models.BecomeRobber;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class BecomeRobberProlongedAction : IProlongedAction
	{
		private readonly BecomeRobberModel _model;

		[CompilerGenerated]
		private readonly LocalizedString _003CLabel_003Ek__BackingField;

		public LocalizedString Label
		{
			[CompilerGenerated]
			get
			{
				return _003CLabel_003Ek__BackingField;
			}
		}

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public long EndTs
		{
			get
			{
				return 0L;
			}
		}

		public long Duration
		{
			get
			{
				return 0L;
			}
		}

		public BecomeRobberProlongedAction(BecomeRobberModel model, LocalizedString label)
		{
		}
	}
}
