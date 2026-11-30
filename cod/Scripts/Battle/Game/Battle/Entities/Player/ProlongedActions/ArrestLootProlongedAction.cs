using System.Runtime.CompilerServices;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class ArrestLootProlongedAction : IProlongedAction, IInterruptAction
	{
		private readonly ProlongedInteractionModel _model;

		private readonly WorldEntitiesModel _worldEntitiesModel;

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

		public ArrestLootProlongedAction(ProlongedInteractionModel model, LocalizedString label, WorldEntitiesModel worldEntitiesModel)
		{
		}

		private long GetDuration()
		{
			return 0L;
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}
	}
}
