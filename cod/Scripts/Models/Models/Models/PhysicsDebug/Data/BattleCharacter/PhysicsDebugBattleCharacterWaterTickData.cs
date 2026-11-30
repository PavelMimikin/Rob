namespace Models.Models.PhysicsDebug.Data.BattleCharacter
{
	public class PhysicsDebugBattleCharacterWaterTickData
	{
		public bool WaterFoundBySphereCast;

		public int WaterZoneEntityIdBySphereCast;

		public float WaterZoneSurfacePlaneDistanceBySphereCast;

		public bool WaterFoundByCollision;

		public int WaterZoneEntityIdByCollision;

		public float WaterZoneSurfacePlaneDistanceByCollision;

		public bool WaterFound;

		public float WaterZoneSurfacePlaneDistance;

		public void Clear()
		{
		}

		public void CopyFrom(PhysicsDebugBattleCharacterWaterTickData source)
		{
		}
	}
}
