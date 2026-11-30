using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.Localization;
using Game.Global.SkinCenter.Model;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Game.Shared.Models;
using Network.Connection;

namespace Game.Global.SkinCenter.UI.ModelUpdaters
{
	public class SkinCenterChangeSexUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnChangeCharacterSex_003Ed__10 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterChangeSexUpdater _003C_003E4__this;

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

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private readonly GlobalLocalizationKeys _localizationKeys;

		private readonly SkinsCheatStateModel _skinsCheatStateModel;

		private readonly SkinCenterModel _skinCenterModel;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalUISoundModel _soundModel;

		private readonly IRoomConnection _roomConnection;

		public SkinCenterChangeSexUpdater(GlobalModel globalModel, SkinCenterDialogModel dialogModel, IRoomConnection roomConnection, GlobalLocalizationKeys localizationKeys, SkinsCheatStateModel skinsCheatStateModel, SkinCenterModel skinCenterModel)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003COnChangeCharacterSex_003Ed__10))]
		private void OnChangeCharacterSex()
		{
		}
	}
}
