using AK.Wwise;
using Core.Pool;
using Core.Updater;
using Game.Global.SoundEmit;
using Models.Models.LootNode;
using Models.Prediction.BattleInput;
using UnityEngine;

namespace Game.Battle.Entities.Building
{
	public class LootNodeAfterUnlockUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private IBattleEntitiesModel _battleEntitiesModel;

		private BattleInputModel _battleInputModel;

		private LootNodeModel _lootNodeModel;

		private SoundEmitter _soundEmitter;

		private Transform _afterUnlockEventTransform;

		private Event _openAfterUnlockEvent;

		private bool _isInProcess;

		public LootNodeAfterUnlockUpdater Init(IBattleEntitiesModel battleEntitiesModel, BattleInputModel battleInputModel, LootNodeModel lootNodeModel, SoundEmitter soundEmitter, Event openAfterUnlockEvent, Transform afterUnlockEventTransform)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		public void Stop()
		{
		}

		protected override void OnUpdate()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
