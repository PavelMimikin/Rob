using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Game.Global.Settings;
using Models.Models.RadioStation;
using Network.Connection;
using UnityEngine.InputSystem;

namespace Game.Battle.Radio
{
	public class RadioInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendChangeRadioStation_003Ed__8 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public RadioInputUpdater _003C_003E4__this;

			public RadioStationModel radioStationModel;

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

		private readonly InputAction _action;

		private readonly IRoomConnection _connection;

		private readonly IBattleEntitiesModel _battleEntitiesModel;

		private readonly RadioStationViewDescriptions _viewDescriptions;

		private readonly IChangeBufferValue<bool> _streamerMode;

		private bool _isMessageSend;

		public RadioInputUpdater(InputAction action, IRoomConnection connection, IBattleEntitiesModel battleEntitiesModel, RadioStationViewDescriptions viewDescriptions, IChangeBufferValue<bool> streamerMode)
		{
		}

		public void Update()
		{
		}

		[AsyncStateMachine(typeof(_003CSendChangeRadioStation_003Ed__8))]
		private void SendChangeRadioStation(RadioStationModel radioStationModel)
		{
		}
	}
}
