using Core.Updater;
using Models.Data.Party;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugLayerPartyMembersUpdater : IUpdater
	{
		private readonly BattlePartyMembersData _data;

		private readonly DebugLayerPartyMembersView _view;

		public DebugLayerPartyMembersUpdater(GameObject parent, BattlePartyMembersData data)
		{
		}

		public void Update()
		{
		}
	}
}
