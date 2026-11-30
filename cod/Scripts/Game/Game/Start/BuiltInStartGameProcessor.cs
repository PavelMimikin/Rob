using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Game.Device;
using Game.Global;
using Game.Global.PlayerPrefsFile;
using Game.Global.Settings;
using Game.Start.ReferencesProvider;
using Game.Steam;
using Inputs;
using Network.Config;
using Start;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Localization;

namespace Game.Start
{
	public class BuiltInStartGameProcessor
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CProcess_003Ed__9 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<IEither<StartGameError, PreparedStartGameResult>> _003C_003Et__builder;

			public BuiltInStartGameProcessor _003C_003E4__this;

			private SettingsPreset _003CsettingsPreset_003E5__2;

			private SettingsModel _003CsettingsModel_003E5__3;

			private ValueFileStorage _003CsettingsStorage_003E5__4;

			private bool _003ChasSavedSettings_003E5__5;

			private string _003CsavedLocale_003E5__6;

			private GameConfig _003CgameConfig_003E5__7;

			private TaskAwaiter<bool> _003C_003Eu__1;

			private TaskAwaiter<IResourceLocator> _003C_003Eu__2;

			private YieldAwaitable.YieldAwaiter _003C_003Eu__3;

			private TaskAwaiter _003C_003Eu__4;

			private TaskAwaiter<Locale> _003C_003Eu__5;

			private object _003C_003Eu__6;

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

		private readonly ViewContainer _viewContainer;

		private readonly InputDeviceResolver _inputDeviceResolver;

		private readonly BuiltInModel _builtInModel;

		private readonly IConfigProvider _configProvider;

		private readonly IReferencesProvider _referencesProvider;

		private readonly ProxyConfigProvider _proxyConfigProvider;

		private readonly IEosInitializer _eosInitializer;

		private readonly ISteamAdapter _steamAdapter;

		public BuiltInStartGameProcessor(BuiltInModel builtInModel, ViewContainer viewContainer, InputDeviceResolver inputDeviceResolver, IConfigProvider configProvider, IReferencesProvider referencesProvider, ProxyConfigProvider proxyConfigProvider, IEosInitializer eosInitializer, ISteamAdapter steamAdapter)
		{
		}

		[AsyncStateMachine(typeof(_003CProcess_003Ed__9))]
		public IAwaiter<IEither<StartGameError, PreparedStartGameResult>> Process()
		{
			return null;
		}

		private static void ApplyDefaultLocalizationSettings(SettingsModel settingsModel, Locale locale, bool isLocaleMissing)
		{
		}

		private static SettingsQualityDescription GetDefaultQuality(BuiltInScreenContent builtInScreenContent, DeviceId deviceId)
		{
			return null;
		}
	}
}
