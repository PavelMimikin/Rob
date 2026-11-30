using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global;
using Game.Global.PlayerPrefsFile;

namespace Game.Steam
{
	public class InitializeSteamCloudPlayerPrefsUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadPrefs_003Ed__6 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ISerializedModel playerPrefsModel;

			public ValueFileStorage fileStorage;

			private TaskAwaiter<bool> _003C_003Eu__1;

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

		private readonly GlobalModel _globalModel;

		private readonly string _playerPrefsFileName;

		private IUpdater _updater;

		private const string _playerPrefsNameTemplate = "{0}_steam_{1}_{2}.dat";

		public InitializeSteamCloudPlayerPrefsUpdater(GlobalModel globalModel, string playerPrefsFileName)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CLoadPrefs_003Ed__6))]
		private void LoadPrefs(ISerializedModel playerPrefsModel, ValueFileStorage fileStorage)
		{
		}
	}
}
