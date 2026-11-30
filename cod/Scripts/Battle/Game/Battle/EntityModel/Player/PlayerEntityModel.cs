using System.Runtime.CompilerServices;
using Framework.Core.Now;
using Game.Battle.DirtyCash;
using Game.Battle.Inventory;
using Game.Global;
using Models.Models.BattleCharacter;
using Models.Models.BattleCharacterSlots;
using Models.Models.SettlementBonus;
using Models.Models.WorldEntities;
using Models.References.Location;

namespace Game.Battle.EntityModel.Player
{
	public class PlayerEntityModel : EntityModel
	{
		[CompilerGenerated]
		private readonly PlayerClientModel _003CClientModel_003Ek__BackingField;

		[CompilerGenerated]
		private readonly BattleCharacterModel _003CServerModel_003Ek__BackingField;

		public readonly long PublicId;

		public PlayerClientModel ClientModel
		{
			[CompilerGenerated]
			get
			{
				return _003CClientModel_003Ek__BackingField;
			}
		}

		public BattleCharacterModel ServerModel
		{
			[CompilerGenerated]
			get
			{
				return _003CServerModel_003Ek__BackingField;
			}
		}

		public PlayerEntityModel(int id, GlobalModel globalModel, BattleCharacterModel serverModel, BattleCharacterSlotModel battleCharacterSlotModel, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, InventoryModels inventoryModels, WorldEntitiesModel worldEntitiesModel, ISetNow now, DirtyCashModel laptopDirtyCashModel)
			: base(0)
		{
		}
	}
}
