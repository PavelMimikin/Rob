using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Core.Now;
using Game.Battle.Inventory;
using Game.Battle.VendorTree.Models;
using Models.Models.BattleCharacter;
using Models.References.Inventory;
using Network.Connection;

namespace Game.Battle.VendorTree
{
	public class VendorTreeGetLockedNodesPriceItemsCountModelUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySendMessage_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public VendorTreeGetLockedNodesPriceItemsCountModelUpdater _003C_003E4__this;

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

		private readonly VendorTreeDialogModel _dialogModel;

		private readonly BattleCharacterModel _battleCharacterModel;

		private readonly GroupsInventoryItemsModel _groupsInventoryItemsModel;

		private readonly IRoomConnection _roomConnection;

		private readonly INow _now;

		private readonly Dictionary<InventoryItemDescription, int> _serverItems;

		private bool? _wasUnlockAvailable;

		private bool _isDisposed;

		private bool _isLoadingItems;

		private float _cooldown;

		public VendorTreeGetLockedNodesPriceItemsCountModelUpdater(BattleModel battleModel, IRoomConnection roomConnection, IRegisterDisposable disposable)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySendMessage_003Ed__13))]
		private void TrySendMessage()
		{
		}
	}
}
