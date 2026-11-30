using Framework.Core.BinaryStream;
using Models.ClientNotification.ClientNotificationSerializer;

namespace Models.ClientNotification.ClientNotificationsSerializer
{
	public class RegionUserClientNotificationSerializers : ClientNotificationSerializers
	{
		private readonly IClientNotificationSerializer<ClientNotification.PartyKicked> _partyKickedSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.PartySettlementLimit> _partySettlementLimitSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.PartyEnterError> _partyEnterErrorSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.FindBattleError> _findBattleErrorSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.FindClanBattleLimit> _findClanBattleLimitSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.JoinSettlementLimit> _joinSettlementLimitSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.ChangePlotAddressFullSettlementError> _changePlotAddressFullSettlementErrorSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.ChangePlotAddressSlotOccupiedError> _changePlotAddressSlotOccupiedErrorSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.PlotAlarm> _plotAlarmSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.JoinSectorCenterLimit> _joinSectorCenterLimitSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.PartySectorCenterLimit> _partySectorCenterLimitSerializer;

		private readonly IClientNotificationSerializer<ClientNotification.AchievementUnlocked> _achievementUnlockedSerializer;

		public override void Encode(IBinaryWriteStream stream, ClientNotification notification)
		{
		}

		protected override bool TryDecode(IBinaryReadStream stream, IClientNotificationHeader header, out ClientNotification data)
		{
			data = null;
			return false;
		}
	}
}
