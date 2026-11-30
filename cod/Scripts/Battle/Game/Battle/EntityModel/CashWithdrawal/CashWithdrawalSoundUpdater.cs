using Core.Pool;
using Core.Updater;
using Game.Global.SoundEmit;
using Game.Shared.Models;
using Models.Models.CashWithdrawal;
using UnityEngine;

namespace Game.Battle.EntityModel.CashWithdrawal
{
	public class CashWithdrawalSoundUpdater : UpdaterPoolItem, IStoppedUpdater
	{
		private CashWithdrawalViewDescriptions _cashWithdrawalViewDescriptions;

		private SoundEmitter _soundEmitter;

		private Transform _soundEntityTransform;

		private BattleUISoundModel _battleUISoundModel;

		private CashWithdrawalClientModel _clientModel;

		private CashWithdrawalEventModel _confirmEventModel;

		private bool _lastValueConfirm;

		private CashWithdrawalClientModel.State _lastState;

		public CashWithdrawalSoundUpdater Init(CashWithdrawalViewDescriptions cashWithdrawalViewDescriptions, SoundEmitter soundEmitter, Transform soundEntityTransform, BattleUISoundModel battleUISoundModel, CashWithdrawalClientModel clientModel, CashWithdrawalEventModel confirmEventModel)
		{
			return null;
		}

		protected override void Dispose()
		{
		}

		protected override void OnUpdate()
		{
		}

		public void Stop()
		{
		}

		private void UpdateState()
		{
		}

		private void UpdateSound2D()
		{
		}

		private void UpdateSound3D()
		{
		}

		void IStoppedUpdater.Update()
		{
		}
	}
}
