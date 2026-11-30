using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using ClientCore.CharacterSlotsModel;
using Core.Updater;
using Game.Battle.EntityModel.Player;
using Models.References.Roulette;
using UI;
using UnityEngine.Localization;

namespace Game.Battle.EntityModel.Roulette.RouletteDialog
{
	public class RouletteDialogListOfBetsViewUpdater : IUpdater
	{
		private class ListOfBetsComparer : IComparer<ValueTuple<bool, int, int>>
		{
			public int Compare([TupleElementNames(new string[] { "isMe", "money", "characterId" })] ValueTuple<bool, int, int> a, [TupleElementNames(new string[] { "isMe", "money", "characterId" })] ValueTuple<bool, int, int> b)
			{
				return 0;
			}
		}

		private static readonly ListOfBetsComparer _comparer;

		private readonly RouletteDialogModel _dialogModel;

		private readonly PlayerEntityModel _player;

		private readonly RouletteDialogView _view;

		private readonly Text<Money> _myBetLabel;

		private readonly Text<string, Money> _characterBetLabel;

		private readonly StringBuilder _stringBuilder;

		private readonly LocalizedString _nameWithTagLabel;

		private readonly ClientCharacterSlotsModel _characterSlotsModel;

		[TupleElementNames(new string[] { "isMe", "money", "characterId" })]
		private readonly List<ValueTuple<bool, int, int>> _listOfBets;

		private readonly RouletteViewDescriptions _rouletteViewDescriptions;

		private RouletteBetDescription _wasHoverBet;

		private long _lastUpdateTickIndex;

		public RouletteDialogListOfBetsViewUpdater(RouletteDialogModel dialogModel, BattleModel battleModel, BattleScreenContent battleScreenContent, RouletteDialogView view)
		{
		}

		public void Update()
		{
		}

		private void UpdateListOfBets(long lastUpdateTickIndex)
		{
		}

		private void FillListOfBets(Dictionary<int, Framework.Replication.Data.Primitive.LongData>.KeyCollection characters)
		{
		}

		private string ListOfBetsToString()
		{
			return null;
		}
	}
}
