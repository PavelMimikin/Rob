using System.Runtime.CompilerServices;
using Models.Models.ArrestTarget;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class SetHandcuffToTargetProlongedAction : IProlongedAction
	{
		private readonly ArrestTargetModel _model;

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

		public SetHandcuffToTargetProlongedAction(ArrestTargetModel model, LocalizedString label)
		{
		}
	}
}
