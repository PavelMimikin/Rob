namespace Models.ClientNotification.ClientNotificationsCollection
{
	public interface IClientNotificationsCollection
	{
		int Count { get; }

		ClientNotification this[int index] { get; }

		void Add(ClientNotification notification);

		void Clear();
	}
}
