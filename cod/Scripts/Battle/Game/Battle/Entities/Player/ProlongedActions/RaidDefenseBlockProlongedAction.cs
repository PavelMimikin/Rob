using System.Runtime.CompilerServices;
using Models.Models.InventoryModel;
using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class RaidDefenseBlockProlongedAction : IProlongedAction, IInterruptAction
	{
		private readonly ProlongedInteractionModel _model;

		private readonly IInventoryModel _inventory;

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

		public RaidDefenseBlockProlongedAction(ProlongedInteractionModel model, IInventoryModel inventory, LocalizedString label)
		{
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}
	}
}
