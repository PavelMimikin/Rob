using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ClientCore.Prediction.BattleInputDataModel;
using Core.Updater;
using Game.Global;
using GameStates;

namespace Game.Battle
{
	public class BattleNetworkQualityAnalyticsUpdater : IUpdater
	{
		private const float _disconnectsWindowSeconds = 300f;

		private const int _disconnectsThreshold = 3;

		private const float _inputsWindowSeconds = 60f;

		private const int _minWindowInputs = 50;

		private const float _unsentInputsThreshold = 0.1f;

		private const float _lostInputsThreshold = 0.1f;

		private const float _percents = 100f;

		private readonly GlobalModel _globalModel;

		private readonly IBattleInputDataModel _battleInputDataModel;

		private readonly RoomConnectionInfo _battleConnectionInfo;

		private readonly NetworkConnectionStatusModel _networkConnectionStatusModel;

		[TupleElementNames(new string[] { "Time", "Reason" })]
		private readonly Queue<ValueTuple<float, int>> _disconnects;

		private bool _wasConnected;

		private bool _wasSendDisconnects;

		private bool _wasSendInputs;

		private float _inputsWindowStartTime;

		private int _windowInputs;

		private int _windowUnsentInputs;

		private float _windowLostInputsSum;

		public BattleNetworkQualityAnalyticsUpdater(GlobalModel globalModel, IBattleInputDataModel battleInputDataModel, RoomConnectionInfo battleConnectionInfo, NetworkConnectionStatusModel networkConnectionStatusModel)
		{
		}

		public void Update()
		{
		}

		private void UpdateDisconnects(float now)
		{
		}

		private static bool IsCausedByNetwork(int disconnectReason)
		{
			return false;
		}

		private void AddDisconnect(float now, int reason)
		{
		}

		private void UpdateInputs(float now)
		{
		}

		private void TrySendInputs()
		{
		}
	}
}
