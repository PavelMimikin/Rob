using Core.Updater;
using Models.Models.BattleCharacter;
using UnityEngine;

namespace Game.Battle.EntityModel.Player.Debug
{
	public class DebugPlayerInventoryUpdater : IUpdater
	{
		private const float _startX = 0f;

		private const float _startY = 60f;

		private const float _equipOffsetX = 2.1f;

		private const float _pocketsOffsetX = 2.5f;

		private const float _pocketsOffsetY = 0f;

		private const float _cellSize = 1f / 3f;

		private const float _inCellPadding = 0.05f;

		private const float _duration = 0.1f;

		private readonly BattleCharacterModel _battleCharacterModel;

		public DebugPlayerInventoryUpdater(BattleCharacterModel battleCharacterModel, GameObject parentGO)
		{
		}

		public void Update()
		{
		}

		private void DrawInventory()
		{
		}

		private void DrawEquip()
		{
		}

		private void DrawPockets()
		{
		}
	}
}
