using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Global;
using Game.Global.Cinematic;
using Game.Global.Localization;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.Model;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Game.Global.UserInited;
using Game.Shared.Models;
using Models.Models.BattleConnection;
using Models.References.Character.Customizer;
using Models.References.Emotion;
using Models.References.Tattoo;
using Network.Connection;
using Network.Connections;

namespace Game.MainMenu.SkinCenter
{
	public class SkinCenterConfirmUpdater : IUpdater
	{
		public enum ApplyToBattleMode
		{
			None = 0,
			OnlyBattle = 1,
			StartGame = 2
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnChangeCharacter_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003COnChangeEmotionSkin_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003COnChangeVehiclesSkins_003Ed__24 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			private Dictionary<Models.References.Car.CarSlotDescription, TemporaryEnumValue<Models.References.Car.CarDescription>>.ValueCollection.Enumerator _003C_003E7__wrap1;

			private TaskAwaiter _003C_003Eu__1;

			private Dictionary<Models.References.Helicopter.HelicopterSlotDescription, TemporaryEnumValue<Models.References.Helicopter.HelicopterDescription>>.ValueCollection.Enumerator _003C_003E7__wrap2;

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
		private struct _003COnChangeWeaponsSkins_003Ed__25 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			private Dictionary<Models.References.Weapon.WeaponBaseDescription, TemporaryEnumValue<Models.References.Weapon.WeaponSkinDescription>>.ValueCollection.Enumerator _003C_003E7__wrap1;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003COnConfirm_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			private TaskAwaiter _003C_003Eu__1;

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
		private struct _003CSendMessage_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterConfirmUpdater _003C_003E4__this;

			public IMessage message;

			public bool setCantConfirmed;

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

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly IInitedModel _regionUserInitedModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly SkinsCheatStateModel _skinsCheatStateModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly List<Task> _changeTasks;

		private readonly Dictionary<EmotionSlotDescription, EmotionDescription> _emotionSlotsToSend;

		private readonly IRoomConnections _roomConnections;

		private readonly ApplyToBattleMode _applyToBattle;

		private readonly BattleConnectionModel _battleConnectionModel;

		private readonly IntroCinematicModel _introCinematicModel;

		private IRoomConnection RoomConnectionsRegionUser
		{
			get
			{
				return null;
			}
		}

		public SkinCenterConfirmUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, IInitedModel regionUserInitedModel, IRoomConnections roomConnections, GlobalLocalizationKeys localizationKeys, SkinsCheatStateModel skinsCheatStateModel, SkinCenterModel skinCenterModel, ApplyToBattleMode applyToBattle)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003COnConfirm_003Ed__19))]
		private void OnConfirm()
		{
		}

		[AsyncStateMachine(typeof(_003COnChangeCharacter_003Ed__20))]
		private Task OnChangeCharacter()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CSendMessage_003Ed__21))]
		private Task SendMessage(IMessage message, bool setCantConfirmed)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003COnChangeEmotionSkin_003Ed__22))]
		private Task OnChangeEmotionSkin()
		{
			return null;
		}

		private static ValueTuple<CharacterBeardDescription, CharacterBodyDescription, CharacterHairDescription, CharacterHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple<CharacterHairColorDescription, CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterMarkDescription, ValueTuple<CharacterKeychainDescription, TattooDescription, CharacterFBodyDescription, CharacterFHairDescription, CharacterFHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple<CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterFMakeupDescription, CharacterFMakeupEyeColorDescription, ValueTuple<CharacterFMakeupLipColorDescription, CharacterFMarkDescription, CharacterKeychainDescription, TattooDescription>>>>> GetValidSkin(CharacterTemporaryModel model, SkinCenterModel skinCenterModel)
		{
			return default(ValueTuple<CharacterBeardDescription, CharacterBodyDescription, CharacterHairDescription, CharacterHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple<CharacterHairColorDescription, CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterMarkDescription, ValueTuple<CharacterKeychainDescription, TattooDescription, CharacterFBodyDescription, CharacterFHairDescription, CharacterFHeadDescription, CharacterHairColorDescription, CharacterHairColorDescription, ValueTuple<CharacterHairColorDescription, CharacterSkinColorDescription, CharacterBagDescription, CharacterMaskDescription, CharacterEyeColorDescription, CharacterFMakeupDescription, CharacterFMakeupEyeColorDescription, ValueTuple<CharacterFMakeupLipColorDescription, CharacterFMarkDescription, CharacterKeychainDescription, TattooDescription>>>>>);
		}

		[AsyncStateMachine(typeof(_003COnChangeVehiclesSkins_003Ed__24))]
		private Task OnChangeVehiclesSkins()
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003COnChangeWeaponsSkins_003Ed__25))]
		private Task OnChangeWeaponsSkins()
		{
			return null;
		}
	}
}
