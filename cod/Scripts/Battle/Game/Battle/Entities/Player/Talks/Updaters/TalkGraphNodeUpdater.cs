using System;
using System.Collections.Generic;
using Core.Updater;
using Game.Global;
using TalkSystem.TalkSystem.Nodes.Primitives;
using TalkSystem.TalkSystem.Runtime;
using TalkSystem.TalkSystem.Runtime.Conditions;
using TalkSystem.TalkSystem.Runtime.Contexts;

namespace Game.Battle.Entities.Player.Talks.Updaters
{
	public class TalkGraphNodeUpdater : IUpdater
	{
		private readonly GlobalModel _globalModel;

		private readonly BattleModel _battleModel;

		private readonly TalkInternalModel _model;

		private readonly List<NpcContextNode> _npcNodesFilter;

		internal TalkGraphNodeUpdater(GlobalModel globalModel, BattleModel battleModel, TalkInternalModel model)
		{
		}

		public void Update()
		{
		}

		private void TryAdd(NpcContextNode node)
		{
		}

		private bool GetConditionResult(RuntimeNode node)
		{
			return false;
		}

		private bool GetResult(BooleanNode node)
		{
			return false;
		}

		private bool GetResult(ComparerNode node)
		{
			return false;
		}

		private ValueData GetResult(PlayerRefNode node)
		{
			return null;
		}

		private bool GetResult(RangeNode node)
		{
			return false;
		}

		private bool GetBoolInputValue(RuntimeNode node)
		{
			return false;
		}

		private ValueData GetCustomInputValue(RuntimeNode node)
		{
			return null;
		}

		private static Exception GetInvalidCast(RuntimeNode node)
		{
			return null;
		}
	}
}
