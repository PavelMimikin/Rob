using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Game.Global.SkinCenter.Context;
using Game.Global.SkinCenter.UI.Models;
using Game.Global.UI.SkinCenter;
using Models.Models.CustomizationModel;
using Network.Connection;

namespace Game.Global.SkinCenter.UI.Inputs
{
	public class SkinCenterDialogInputRules
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003COnShowMaskToggle_003Ed__12 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public SkinCenterDialogInputRules _003C_003E4__this;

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

		private readonly GlobalModel _globalModel;

		private readonly IRoomConnection _connection;

		private readonly ICustomizationModel _customizationModel;

		private readonly SkinCenterSceneModel _skinCenterSceneModel;

		private bool _isInProgress;

		public SkinCenterDialogInputRules(SkinCenterDialogModel dialogModel, GlobalModel globalModel, IRoomConnection connection, ICustomizationModel customizationModel)
		{
		}

		public void OnBack()
		{
		}

		public void OnClose()
		{
		}

		public void OnArrowRight()
		{
		}

		public void OnArrowLeft()
		{
		}

		public void OnSexSwitch()
		{
		}

		[AsyncStateMachine(typeof(_003COnShowMaskToggle_003Ed__12))]
		public void OnShowMaskToggle()
		{
		}

		public void OnBuyFor()
		{
		}

		public void OnToReputation()
		{
		}

		private string GetItemSkinId()
		{
			return null;
		}

		public void OnItemClicked(ISkinCenterSelectableContext itemContext)
		{
		}

		public void OnItemBeganHover(ISkinCenterHoverContext itemContext)
		{
		}

		public void OnTabClicked(SkinCenterTab tab)
		{
		}

		public void OnPrimaryColorClicked()
		{
		}

		public void OnSecondaryColorClicked()
		{
		}

		public void OnTertiaryColorClicked()
		{
		}
	}
}
