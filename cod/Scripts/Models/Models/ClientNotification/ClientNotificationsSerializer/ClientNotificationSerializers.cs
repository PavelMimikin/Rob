using System.Collections.Generic;
using Framework.Core.BinaryStream;
using Models.ClientNotification.ClientNotificationSerializer;

namespace Models.ClientNotification.ClientNotificationsSerializer
{
	public abstract class ClientNotificationSerializers : IClientNotificationSerializers
	{
		private readonly List<IClientNotificationHeader> _headers;

		protected byte Index
		{
			get
			{
				return 0;
			}
		}

		protected T AddHeader<T>(T header) where T : IClientNotificationHeader
		{
			return default(T);
		}

		public abstract void Encode(IBinaryWriteStream stream, ClientNotification notification);

		protected void Encode<TSerializer, TData>(IBinaryWriteStream stream, TSerializer serializer, TData data) where TSerializer : IClientNotificationSerializer<TData> where TData : ClientNotification
		{
		}

		public bool TryDecode(IBinaryReadStream stream, out ClientNotification notification)
		{
			notification = null;
			return false;
		}

		protected abstract bool TryDecode(IBinaryReadStream stream, IClientNotificationHeader header, out ClientNotification data);

		protected bool TryDecode<T>(IBinaryReadStream stream, IClientNotificationSerializer<T> serializer, out ClientNotification data) where T : ClientNotification
		{
			data = null;
			return false;
		}
	}
}
