using System.Collections.Generic;
using Models.Models.ClanBattle;
using Models.Models.PhysicsScene;
using Models.Physics.PhysicsBodies;
using Models.References.Location;

namespace Models.Models.ClanBattleTeamZones
{
	public class ClanBattleTeamZonesModel
	{
		private readonly ClanBattleModel _clanBattleModel;

		private readonly LocationDescription _locationDescription;

		private readonly PhysicsSceneModel _physicsSceneModel;

		private readonly List<PhysicsBodyId> _bodyIds;

		public ClanBattleTeamZonesModel(ClanBattleModel clanBattleModel, LocationDescription locationDescription, PhysicsSceneModel physicsSceneModel)
		{
		}

		public void Block()
		{
		}

		public void Unblock()
		{
		}
	}
}
