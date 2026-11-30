using System.Runtime.CompilerServices;
using Models.Models.ProlongedInteraction;
using Models.Models.WorldEntities;
using Models.Prediction.BattleInput;
using UnityEngine.Localization;

namespace Game.Battle.Entities.Player.ProlongedActions
{
	public class TakeCashProlongedAction : IProlongedAction, IInterruptAction
	{
		private readonly ProlongedInteractionModel _model;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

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

		public TakeCashProlongedAction(ProlongedInteractionModel model, LocalizedString label, IBattleEntitiesModel battleEntitiesModel)
		{
		}

		public void Interrupt(BattleInputModel battleInputModel)
		{
		}

		private long GetDuration(int entityId)
		{
			return 0L;
		}
	}
}
