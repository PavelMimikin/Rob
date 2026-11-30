using System.Numerics;
using Framework.Core.Collections;
using Models.Models.BattleCharacter;
using Models.Models.InteractEntity;
using Models.Models.LaunderingCable;
using Models.Models.SettlementHelperModel;
using Models.Models.WorldInterruptModel;
using Models.References;
using Models.References.Battle;
using Models.References.Input;

namespace Models.Models.ProlongedInteractionHandler.Handlers
{
	public class RepairLaunderingCableModel : CommonProlongedInteractionHandlerModel
	{
		private readonly ReadOnly.Dictionary<int, LaunderingCableModel> _launderingCableModels;

		private readonly ReadOnly.Dictionary<int, IInteractEntityModel> _interactEntities;

		private readonly ReadOnly.Dictionary<int, PlotSlotDescription> _plotSlotByEntity;

		private readonly ISettlementHelperModel _settlementHelperModel;

		private readonly IWorldInterruptModel _worldInterruptModel;

		public override MutuallyExclusiveProcessesDescription Process
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StartCommand
		{
			get
			{
				return null;
			}
		}

		internal override UseEntityCommandDescription StopCommand
		{
			get
			{
				return null;
			}
		}

		public RepairLaunderingCableModel(ReadOnly.Dictionary<int, LaunderingCableModel> launderingCableModels, ReadOnly.Dictionary<int, IInteractEntityModel> interactEntities, ReadOnly.Dictionary<int, PlotSlotDescription> plotSlotByEntity, ISettlementHelperModel settlementHelperModel, IWorldInterruptModel worldInterruptModel)
		{
		}

		public override bool CheckInteractionStart(UseEntityCommandDescription command, int useEntityId, PlayerRoleDescription playerRole)
		{
			return false;
		}

		public override void HandelRequest(long now, int entityId, ProlongedInteractionInputDescription prolongedInteractionInput, BattleCharacterModel characterModel)
		{
		}

		public override bool TryFinishPrediction(long now, BattleCharacterModel characterModel)
		{
			return false;
		}

		public override bool TryGetTargetPosition(int entityId, out Vector3 position)
		{
			position = default(Vector3);
			return false;
		}
	}
}
