using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Value.Values;
using Game.Global.Localization;
using Models.References;
using Models.References.Realm;
using Network.Connection;
using UI;

namespace Game.Global
{
	public static class BuySettlementRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CBuy_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			[TupleElementNames(new string[] { "success", "errorMessage" })]
			public AsyncBuilder<ValueTuple<bool, string>> _003C_003Et__builder;

			public IRoomConnection regionUserConnection;

			public SectorDescription sector;

			public SettlementDescription settlement;

			public string settlementName;

			public GlobalModel globalModel;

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

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CCheatBuy_003Ed__1 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<IValue, IValue>> _003C_003Et__builder;

			public IRoomConnection regionUserConnection;

			public SectorDescription sector;

			public SettlementDescription settlement;

			public GlobalModel globalModel;

			public GlobalLocalizationKeys globalLocalizationKeys;

			public Text alreadyHasSameName;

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

		[AsyncStateMachine(typeof(_003CBuy_003Ed__0))]
		public static IAwaiter<ValueTuple<bool, string>> Buy(SectorDescription sector, SettlementDescription settlement, string settlementName, IRoomConnection regionUserConnection, GlobalModel globalModel)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CCheatBuy_003Ed__1))]
		public static IAwaiter<IEither<IValue, IValue>> CheatBuy(SectorDescription sector, SettlementDescription settlement, IRoomConnection regionUserConnection, GlobalModel globalModel, GlobalLocalizationKeys globalLocalizationKeys, Text alreadyHasSameName)
		{
			return null;
		}

		private static void HandleResponse<T>(IEither<IValue, IValue> response, GlobalModel globalModel, out string errorMessage)
		{
			errorMessage = null;
		}
	}
}
