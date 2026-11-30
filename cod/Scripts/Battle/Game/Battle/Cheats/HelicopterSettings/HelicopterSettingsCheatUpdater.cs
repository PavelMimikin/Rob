using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core.Updater;
using Framework.Replication.Enum;
using Models.Models.WorldSettingsOverride;
using Models.References.Helicopter;
using Network.Connection;

namespace Game.Battle.Cheats.HelicopterSettings
{
	public class HelicopterSettingsCheatUpdater : IUpdater
	{
		private enum InputCommand
		{
			Empty = 0,
			FillHandlingWithReferences = 1,
			FillHandlingWithOverride = 2,
			SetNewHandlingSettings = 3,
			FillSuspensionWithReferences = 4,
			FillSuspensionWithOverride = 5,
			SetNewSuspensionSettings = 6,
			FillChassisWithReferences = 7,
			FillChassisWithOverride = 8,
			SetNewChassisSettings = 9,
			FillEngineWithReferences = 10,
			FillEngineWithOverride = 11,
			SetNewEngineSettings = 12
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CSendSetHelicopterChassisSettingsOverrideMessage_003Ed__21 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HelicopterSettingsCheatUpdater _003C_003E4__this;

			public HelicopterDescription helicopterDescription;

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
		private struct _003CSendSetHelicopterEngineSettingsOverrideMessage_003Ed__22 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HelicopterSettingsCheatUpdater _003C_003E4__this;

			public HelicopterDescription helicopterDescription;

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
		private struct _003CSendSetHelicopterHandlingSettingsOverrideMessage_003Ed__19 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HelicopterSettingsCheatUpdater _003C_003E4__this;

			public HelicopterDescription helicopterDescription;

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
		private struct _003CSendSetHelicopterSuspensionSettingsOverrideMessage_003Ed__20 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public HelicopterSettingsCheatUpdater _003C_003E4__this;

			public HelicopterDescription helicopterDescription;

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

		private readonly HelicopterSettingsCheatView _view;

		private readonly WorldSettingsOverrideModel _worldSettingsOverrideModel;

		private readonly IRoomConnection _roomConnection;

		private ReadOnlyEnum<HelicopterDescription> HelicopterDescriptionsEnum
		{
			get
			{
				return null;
			}
		}

		public HelicopterSettingsCheatUpdater(HelicopterSettingsCheatView view, WorldSettingsOverrideModel worldSettingsOverrideModel, IRoomConnection roomConnection)
		{
		}

		public void Update()
		{
		}

		private void FillHandlingWithReferences()
		{
		}

		private void FillHandlingWithOverride()
		{
		}

		private void SetNewHandlingSettings()
		{
		}

		private void FillSuspensionWithReferences()
		{
		}

		private void FillSuspensionWithOverride()
		{
		}

		private void SetNewSuspensionSettings()
		{
		}

		private void FillChassisWithReferences()
		{
		}

		private void FillChassisWithOverride()
		{
		}

		private void SetNewChassisSettings()
		{
		}

		private void FillEngineWithReferences()
		{
		}

		private void FillEngineWithOverride()
		{
		}

		private void SetNewEngineSettings()
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetHelicopterHandlingSettingsOverrideMessage_003Ed__19))]
		private void SendSetHelicopterHandlingSettingsOverrideMessage(HelicopterDescription helicopterDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetHelicopterSuspensionSettingsOverrideMessage_003Ed__20))]
		private void SendSetHelicopterSuspensionSettingsOverrideMessage(HelicopterDescription helicopterDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetHelicopterChassisSettingsOverrideMessage_003Ed__21))]
		private void SendSetHelicopterChassisSettingsOverrideMessage(HelicopterDescription helicopterDescription)
		{
		}

		[AsyncStateMachine(typeof(_003CSendSetHelicopterEngineSettingsOverrideMessage_003Ed__22))]
		private void SendSetHelicopterEngineSettingsOverrideMessage(HelicopterDescription helicopterDescription)
		{
		}

		private InputCommand ReadInput()
		{
			return InputCommand.Empty;
		}

		private void ClearInput()
		{
		}
	}
}
