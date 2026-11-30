using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Framework.Async.AsyncBuilder;
using Framework.Async.Awaiter;
using Game.Common;
using Game.Global;
using Game.Global.CharacterCustomization;
using Game.Global.Cinematic;
using Game.Global.ModalDialog;
using Game.Global.SkinCenter;
using Game.Global.UI;
using Game.Global.UI.SkinCenter;
using Game.Global.UserInited;
using Game.Locations;
using Game.Shared;
using Game.Shared.Models;
using GameStates;
using Inputs;
using Models.References.Location;
using Network.Config;
using Network.Connection;
using Network.Connections;
using UI;
using Utils.SkySystem;

namespace Game.Battle
{
	public class StartGameScreenUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnNicknameSubmit_003Ed__36 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public StartGameScreenUpdater _003C_003E4__this;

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
		private struct _003CSetNickname_003Ed__37 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncBuilder<bool> _003C_003Et__builder;

			public StartGameScreenUpdater _003C_003E4__this;

			public string nickname;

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

		private readonly Func<IRegisterDisposable, LocationDescription, BattleScreenUpdater> _createBattleUpdatersMethod;

		private readonly SkinCenterDialogModel _dialogModel;

		private readonly CharacterCustomizationSceneView _characterCustomization;

		private readonly LocationDescription _location;

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly StartGameScreenContent _startGameScreenContent;

		private readonly SkinCenterModel _userSkinCenterModel;

		private readonly IRoomConnection _userRoomConnection;

		private readonly IInitedModel _regionUserInitedModel;

		private readonly StartGameModel _startGameModel;

		private readonly IRegisterDisposable _disposable;

		private readonly ModalInputFieldModel _nicknameInputField;

		private readonly NicknameValidationDescription _nicknameValidationDescription;

		private readonly LoadingModel _loadingModel;

		private readonly LoadedContentScope _pendingScope;

		private ModalDialogData _editNicknameDataModel;

		private readonly List<IUpdater> _startGameUpdaters;

		private readonly StartGameScreenFactory _startGameScreenFactory;

		private readonly SkyController _locationSkyController;

		private readonly LoadScreensModel _loadScreensModel;

		private BattleScreenUpdater _battleUpdaters;

		private bool _inChangeNickNameProgress;

		private IntroCinematicModel _introCinematicModel;

		private float _currZoom;

		private bool _wasLoadedBattle;

		private readonly TaskCompletionSource<bool> _maleLoadingCompletion;

		private bool _alreadyZoomed;

		private bool _isDialogOpenRequested;

		public StartGameScreenUpdater(Func<IRegisterDisposable, LocationDescription, BattleScreenUpdater> createBattleUpdatersMethod, InputActions inputActions, LocationDescription location, GlobalModel globalModel, NetworkStatusModel networkStatusModel, GlobalScreenContent globalScreenContent, InputHandlersManager inputHandlersManager, StartGameScreenContent startGameScreenContent, UiContainersView uiContainersView, IRoomConnection userRoomConnection, IInitedModel regionUserInitedModel, IRoomConnections roomConnections, ConnectionState connectionState, StartGameModel startGameModel, IRegisterDisposable disposable, BuiltInScreenContent builtInScreenContent, GameConfig gameConfig, BattleScreenContent battleScreenContent, LoadScreensModel loadScreensModel)
		{
		}

		public void Update()
		{
		}

		private void TryOpenDialog()
		{
		}

		private static SkyController FindLocationSkyController(LocationViewDescription locationViewDescription)
		{
			return null;
		}

		private void SetMaleSnapshot()
		{
		}

		private void OnConfirmAction()
		{
		}

		public void ShowEditNickname()
		{
		}

		[AsyncStateMachine(typeof(_003COnNicknameSubmit_003Ed__36))]
		private void OnNicknameSubmit()
		{
		}

		[AsyncStateMachine(typeof(_003CSetNickname_003Ed__37))]
		private IAwaiter<bool> SetNickname(string nickname)
		{
			return null;
		}

		private bool NotifyValidator(string name, out IText error)
		{
			error = null;
			return false;
		}

		private bool FinalValidator(string name, out IText error)
		{
			error = null;
			return false;
		}
	}
}
