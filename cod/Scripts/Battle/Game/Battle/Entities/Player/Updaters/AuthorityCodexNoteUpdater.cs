using Core.Updater;
using Game.Global.Codex.Models;
using Models.Models.RobberAuthority;

namespace Game.Battle.Entities.Player.Updaters
{
	public class AuthorityCodexNoteUpdater : IUpdater
	{
		private readonly RobberAuthorityModel _authority;

		private readonly ClientCodexModel _codex;

		private int _points;

		public AuthorityCodexNoteUpdater(RobberAuthorityModel authority, ClientCodexModel codex)
		{
		}

		public void Update()
		{
		}
	}
}
