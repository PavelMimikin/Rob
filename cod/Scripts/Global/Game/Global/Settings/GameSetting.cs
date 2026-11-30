using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Framework.Core.Maybe;
using Framework.Value.Values;
using Game.Common;
using Game.Global.PlayerPrefsFile;
using Inputs;
using Network.Connections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Global.Settings
{
	public class GameSetting
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CTrySave_003Ed__31 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public GameSetting _003C_003E4__this;

			public IValue settingsSerialized;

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

		[CompilerGenerated]
		private readonly string[] _003CLocaleIdentifiers_003Ek__BackingField;

		private readonly GameSettingsModel _gameSettingsModel;

		private readonly ISerializedModel _settings;

		private readonly ValueFileStorage _settingsDataStorage;

		private readonly PreferredSettingsApplier _preferredSettingsApplier;

		private readonly ResolutionViewDescription _resolutionViewDescription;

		private readonly InputActionAsset _actionAsset;

		private readonly IRoomConnections _roomConnections;

		private readonly AdvancedGameSettings _advancedGameSettings;

		private readonly ISerializedModel _defaultSettings;

		public GameSettingsModel GameSettingsModel
		{
			get
			{
				return null;
			}
		}

		public bool IsDirty
		{
			get
			{
				return false;
			}
		}

		public string[] LocaleIdentifiers
		{
			[CompilerGenerated]
			get
			{
				return _003CLocaleIdentifiers_003Ek__BackingField;
			}
		}

		public float DirtyChangeTs { get; set; }

		public GameSetting(AdvancedGameSettings advancedGameSettings, SettingsPreset settingsPreset, SettingsModel settings, string[] localeIdentifiers, ValueFileStorage settingsDataStorage, PreferredSettingsApplier preferredSettingsApplier, ResolutionViewDescription resolutionViewDescription, SettingsQualityDescription defaultPlatformQuality, string defaultLocale, SoundLocalizationDescription defaultSoundLocalization, InputActionAsset actionAsset, IRoomConnections roomConnections, DeviceId deviceModelCurrentDeviceId)
		{
		}

		public void Apply()
		{
		}

		public void ResetToDefaultSettings()
		{
		}

		private bool HasBindingOverrides()
		{
			return false;
		}

		private void SendSocialSettings()
		{
		}

		public void SetControlSettings()
		{
		}

		public void ApplyPreferredSettings()
		{
		}

		public void DiscardFieldsBuffers()
		{
		}

		public void ResetAudioDevice(IChangeBufferValue<string> deviceSetting)
		{
		}

		public Vector2Int GetResolutionById(string resolutionId)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default(Vector2Int);
		}

		private void TrySave()
		{
		}

		[AsyncStateMachine(typeof(_003CTrySave_003Ed__31))]
		private void TrySave(IValue settingsSerialized)
		{
		}
	}
}
