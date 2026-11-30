using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Core;
using Core.Updater;
using Framework.Ecs.Message;
using Game.Global.Clan.Model;
using Game.Global.Localization;
using Game.UI;
using Models.References.ClanBattle;
using Models.References.Realm;
using Network.Connection;

namespace Game.Global.Clan.ClanDialog.ProtectionContainer
{
	public class ClanProtectionInputUpdater : IUpdater
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct _003CChangeStartOffsetIndex_003Ed__13 : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncVoidMethodBuilder _003C_003Et__builder;

			public ClanProtectionInputUpdater _003C_003E4__this;

			public int newOffset;

			private Message _003Cmessage_003E5__2;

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

		private readonly GlobalModel _globalModel;

		private readonly ClanLocalization _clanLocalization;

		private readonly IUpdater _conquestObjectsUpdater;

		private readonly IUpdater _sectorsUpdater;

		private readonly IRoomConnection _regionRoomConnection;

		private readonly InputActions _inputActions;

		private readonly GlobalLocalizationKeys _globalLocalizationKeys;

		private ProtectionContext _protectionContext;

		private bool _isRequesting;

		public ClanProtectionInputUpdater(GlobalModel globalModel, ClickableItemsModel<EnumValue<ClanConquestObjectTypeDescription>> protectionsClickableModel, ClickableItemsModel<EnumValue<SectorDescription>> protectionsSectorsClickableModel, GlobalLocalizationKeys globalLocalizationKeys, IRoomConnection regionRoomConnection, InputActions inputActions)
		{
		}

		private void OnClickConquestObjectChangeTime(EnumValue<ClanConquestObjectTypeDescription> descriptionValue)
		{
		}

		private void OnClickSectorChangeTime(EnumValue<SectorDescription> descriptionValue)
		{
		}

		private void OnClickChangeTime(int currentOffset)
		{
		}

		[AsyncStateMachine(typeof(_003CChangeStartOffsetIndex_003Ed__13))]
		private void ChangeStartOffsetIndex(int newOffset)
		{
		}

		public void Update()
		{
		}
	}
}
