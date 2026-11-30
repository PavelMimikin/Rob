using System.Runtime.CompilerServices;
using Models.Models.ProlongedInteraction;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class ReviveCharacterProlongedAction : IProlongedAction, IInterruptAction
	{
		private readonly ProlongedInteractionModel _model;

		private int _entityId;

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

		public bool UsePredictExtraTime
		{
			get
			{
				return false;
			}
		}

		public bool IsShowAim
		{
			get
			{
				return false;
			}
		}

		public ReviveCharacterProlongedAction(ProlongedInteractionModel model, LocalizedString label)
		{
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}

		public void UpdateInterruptData()
		{
		}
	}
}
