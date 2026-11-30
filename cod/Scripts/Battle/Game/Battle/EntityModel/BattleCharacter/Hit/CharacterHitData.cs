using System.Numerics;

namespace Game.Battle.EntityModel.BattleCharacter.Hit
{
	public class CharacterHitData
	{
		public long TickIndex;

		public int EntityId;

		public Vector3 PositionDiff;

		public CharacterHitData(long tickIndex, int entityId, Vector3 positionDiff)
		{
		}
	}
}
