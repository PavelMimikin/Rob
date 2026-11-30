using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.DirtyCash;
using Models.Models.BattleCharacter;
using Network.Connection;

namespace Game.Battle.Laptop
{
	public class LaptopDirtyCashCountModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySendMessage_003Ed__16 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public LaptopDirtyCashCountModelUpdater _003C_003E4__this;

			private object _003C_003Eu__1;

			private void MoveNext()
			{
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private const float _cooldownTime = 2f;

		private readonly BattleModel _battleModel;

		private readonly int _traderEntityId;

		private readonly LaptopDialogModel _dialogModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly DirtyCashModel _dirtyCashModel;

		private readonly LaptopViewDescriptions _laptopViewDescriptions;

		private readonly IRoomConnection _roomConnection;

		private readonly INow _now;

		private bool _isDisposed;

		private bool _isLoading;

		private float _tsToUpdate;

		private bool _isVendorTreeOpened;

		public LaptopDirtyCashCountModelUpdater(BattleModel battleModel, LaptopDialogModel dialogModel, BattleCharacterModel battleCharacterModel, LaptopViewDescriptions laptopViewDescriptions, IRoomConnection roomConnection, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		private void UpdateSourceAmount()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendMessage_003Ed__16))]
		private void TrySendMessage()
		{
		}
	}
}
