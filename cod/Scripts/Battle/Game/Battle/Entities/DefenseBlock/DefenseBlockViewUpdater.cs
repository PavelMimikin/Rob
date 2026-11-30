using System.Collections.Generic;
using Core;
using Core.Updater;
using Game.Common;
using Game.Targets;
using Models.Models.DefenseBlock;

namespace Game.Battle.Entities.DefenseBlock
{
	public class DefenseBlockViewUpdater : IUpdater
	{
		private readonly List<IUpdater> _updaters;

		public DefenseBlockViewUpdater(DefenseBlockModel defenseBlockModel, DefenseBlockPublicModel defenseBlock, IDefenseBlockView view, BattleModel battleModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, ITargetSubsystem targetSubsystem, IRegisterDisposable disposable, ITargetProvider targetProvider, ITargetObject targetObject)
		{
		}

		public void Update()
		{
		}
	}
}
