using Models.Models.TransformModel;
using Models.References.DamageZone;
using Models.References.Inventory;

namespace Models.Models.BattleSystemsAnalytics
{
	public interface IBattleSystemsAnalyticsModel
	{
		void SendEmote(int entityId, string emoteId);

		void SendItemUsed(int entityId, InventoryItemDescription item, bool isFromPocket, ITransformModel transformModel);

		void SendAffectedByDamageZoneEffect(int entityId, DamageZoneEffectDescription effect, ITransformModel transformModel);
	}
}
