using System;
using System.Runtime.CompilerServices;
using Core.Updater;
using Game.Shared.Models;
using Inputs;

namespace Game.Global.PoliceReinforcementInvitePopup
{
	public class PoliceReinforcementInvitePopupInputUpdater : IInputHandler
	{
		private readonly PoliceReinforcementInvitePopupModel _popupModel;

		private readonly GlobalUISoundModel _uiSoundModel;

		[CompilerGenerated]
		private readonly ValueTuple<InputMask, IUpdater>[] _003CHandlers_003Ek__BackingField;

		public ValueTuple<InputMask, IUpdater>[] Handlers
		{
			[CompilerGenerated]
			get
			{
				return _003CHandlers_003Ek__BackingField;
			}
		}

		public InputHandlerPriority Priority
		{
			get
			{
				return InputHandlerPriority.Common;
			}
		}

		public PoliceReinforcementInvitePopupInputUpdater(PoliceReinforcementInvitePopupModel popupModel, PoliceReinforcementInvitePopupView popupView, InputActions inputActions, GlobalUISoundModel uiSoundModel)
		{
		}

		private void Accept()
		{
		}

		private void Decline()
		{
		}
	}
}
