namespace Models.ClientNotification.ClientNotificationSerializer
{
	public interface IClientNotificationSerializer<T> : IClientNotificationHeader, IClientNotificationEncoder<T>, IClientNotificationDecoder<T> where T : ClientNotification
	{
	}
}
