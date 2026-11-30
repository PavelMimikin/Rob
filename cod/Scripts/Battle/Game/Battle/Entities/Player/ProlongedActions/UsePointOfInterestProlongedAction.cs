using System.Runtime.CompilerServices;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class UsePointOfInterestProlongedAction : IProlongedAction, IInterruptAction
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

		public UsePointOfInterestProlongedAction(ProlongedInteractionModel model, LocalizedString label, WorldEntitiesModel worldEntitiesModel)
		{
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}

		private long GetUseTime(int entityId)
		{
			return 0L;
		}
	}
}
