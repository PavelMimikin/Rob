using Framework.Replication.Data.Primitive;
using Models.References.ClanBattle;

namespace Models.Models.ClanBattleVehicleTeamOwner
{
	public class ClanBattleVehicleTeamOwnerModel
	{
		private readonly IPrimitiveData<ClanBattleTeamDescription> _dataTeamOwner;

		public ClanBattleTeamDescription TeamDescription
		{
			get
			{
				return null;
			}
		}

		public ClanBattleVehicleTeamOwnerModel(IPrimitiveData<ClanBattleTeamDescription> dataTeamOwner)
		{
		}

		public void SetTeam(ClanBattleTeamDescription team)
		{
		}

		public void Clear()
		{
		}
	}
}
