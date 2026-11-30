using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.ImprisonmentYears;
using Game.Global.Localization;
using Game.Global.Reputation;
using Game.Global.SkinCenter;
using Game.Shared.Models;
using Inputs;
using Models.Models.CustomizationModel;
using Models.References.GlobalProgression;
using Network.Connection;

namespace Game.Global.Tattoo.Dialog
{
	public class TattooUnlockDialogInputHandler : IInputHandler
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CUnlockAndSetTattoo_003Ed__17 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public TattooUnlockDialogInputHandler _003C_003E4__this;

			private ImprisonmentAwardItemDescription _003CawardItemDescription_003E5__2;

			private int _003CunlockSessionId_003E5__3;

			private bool _003Csuccess_003E5__4;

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

		private readonly TattooUnlockDialogModel _tattooUnlockDialogModel;

		private readonly ImprisonmentAwardClaimStateModel _claimStateModel;

		private readonly IImprisonmentYearsReadonlyModel _imprisonmentYearsModel;

		private readonly ICustomizationModel _customization;

		private readonly IRoomConnection _roomConnection;

		private readonly PersonalNotificationModel _personalNotificationModel;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private readonly GlobalUISoundModel _uiSoundModel;

		private readonly IImprisonmentYearsReadonlyModel _claimedImprisonmentYearsModel;

		private bool _isProgress;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public TattooUnlockDialogInputHandler(GlobalModel globalModel, SkinCenterModel skinCenterModel, IImprisonmentYearsReadonlyModel claimedImprisonmentYearsModel, IRoomConnection roomConnection, InputActions inputActions, TattooUnlockDialogView view, PersonalNotificationModel personalNotificationModel, GlobalLocalizationKeys globalLocalizationKeys, GlobalUISoundModel uiSoundModel, IImprisonmentYearsReadonlyModel imprisonmentYearsModel)
		{
		}

		private void Confirm()
		{
		}

		[AsyncStateMachine(typeof(_003CUnlockAndSetTattoo_003Ed__17))]
		private void UnlockAndSetTattoo()
		{
		}

		private void Close()
		{
		}
	}
}
