using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Inputs;
using Network.Connections;
using UnityEngine.InputSystem;

namespace Game.Global.Settings
{
	public static class GameSettingsProcessor
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProcess_003Ed__0 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public GlobalModel globalModel;

			public GlobalScreenContent globalScreenContent;

			public BuiltInScreenContent builtInScreenContent;

			public InputActionAsset actionAsset;

			public SettingsModel settings;

			public string[] localeIdentifiers;

			public ValueFileStorage settingsDataStorage;

			public IRoomConnections roomConnections;

			private GameSetting _003CgameSetting_003E5__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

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

		[AsyncStateMachine(typeof(_003CProcess_003Ed__0))]
		public static Task Process(SettingsModel settings, string[] localeIdentifiers, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BuiltInScreenContent builtInScreenContent, ValueFileStorage settingsDataStorage, InputActionAsset actionAsset, IRoomConnections roomConnections)
		{
			return null;
		}

		private static SettingsQualityDescription GetDefaultQuality(BuiltInScreenContent builtInScreenContent, DeviceId deviceId)
		{
			return null;
		}
	}
}
