using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Core.Maybe;
using Framework.Value.Values;

namespace Game.Global.PlayerPrefsFile
{
	public class SavePlayerPrefsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CWriteIntoStorage_003Ed__7 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SavePlayerPrefsUpdater _003C_003E4__this;

			public IValue data;

			private TaskAwaiter<Maybe<Exception>> _003C_003Eu__1;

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

		private readonly ISerializedModel _playerPrefsModel;

		private readonly ValueFileStorage _localStorage;

		private const float _ioCooldownInSeconds = 10f;

		private float _cooldownEndTs;

		private bool _inProgress;

		public SavePlayerPrefsUpdater(PlayerPrefsModel playerPrefsModel, ValueFileStorage localStorage)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CWriteIntoStorage_003Ed__7))]
		private void WriteIntoStorage(IValue data)
		{
		}
	}
}
