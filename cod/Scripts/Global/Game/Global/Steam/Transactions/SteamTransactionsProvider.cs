using System;
using Core.Updater;
using Game.Steam;
using Steamworks;

namespace Game.Global.Steam.Transactions
{
	public class SteamTransactionsProvider : IUpdater, IDisposable
	{
		private readonly SteamModel _model;

		private Callback<MicroTxnAuthorizationResponse_t> _microTxnAuthorizationResponse;

		public SteamTransactionsProvider(SteamModel model)
		{
		}

		public void Update()
		{
		}

		private void OnMicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
		{
		}

		public void Dispose()
		{
		}
	}
}
