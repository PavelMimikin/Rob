using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Content.ContentWrappers;
using Core;
using Core.Updater;
using Game.Common;
using Game.Global.SkinCenter;
using Game.Global.SkinCenter.Scene;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UserInited;
using GameStates;
using Inputs;
using Network.Connections;
using UnityEngine;

namespace Game.Global.CharacterCustomization
{
	public class CharacterCustomizationDialogUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CLoadSprites_003Ed__11 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterSceneModel skinCenterSceneModel;

			public CancellationToken token;

			public SkinCenterSpriteContent spriteContent;

			public SkinCenterSpriteAtlasContent spriteAtlasContent;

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
		private struct _003CUnloadSprites_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncTaskMethodBuilder _003C_003Et__builder;

			public SkinCenterSceneModel skinCenterSceneModel;

			public CancellationToken token;

			public SkinCenterSpriteContent spriteContent;

			public SkinCenterSpriteAtlasContent spriteAtlasContent;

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

		private readonly GlobalModel _globalModel;

		private readonly GlobalScreenContent _globalScreenContent;

		private readonly IUpdater _modelUpdaters;

		private readonly IUpdater _viewUpdaters;

		private readonly IUpdater _sceneUpdater;

		private readonly CharacterCustomizationDialogActivityModel _activityModel;

		private readonly GameObject _root;

		private readonly IInputHandler _handler;

		private readonly InputHandlersManager _inputHandlersManager;

		private bool _isActive;

		public CharacterCustomizationDialogUpdater(GlobalModel globalModel, SkinCenterSceneView mainMenuSceneView, IInitedModel regionUserInitedModel, CachedLoadedComponentContent<KeyboardCharacterCustomizationDialogView> keyboardCharacterCustomizationDialogView, CachedLoadedComponentContent<TouchCharacterCustomizationDialogView> touchCharacterCustomizationDialogView, GameObject objectEventView, SkinCenterModel userSkinCenterModel, GlobalScreenContent globalScreenContent, Transform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, ConnectionState connectionState, IRoomConnections roomConnections, CharacterCustomizationDialogActivityModel activityModel, IRegisterDisposable registerDisposable)
		{
		}

		[AsyncStateMachine(typeof(_003CLoadSprites_003Ed__11))]
		private Task LoadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel)
		{
			return null;
		}

		[AsyncStateMachine(typeof(_003CUnloadSprites_003Ed__12))]
		private Task UnloadSprites(SkinCenterSpriteContent spriteContent, CancellationToken token, SkinCenterSpriteAtlasContent spriteAtlasContent, SkinCenterSceneModel skinCenterSceneModel)
		{
			return null;
		}

		public void ShowQuitDialog()
		{
		}

		private void Quit()
		{
		}

		private void SetActive(bool isActive)
		{
		}

		public void Update()
		{
		}
	}
}
