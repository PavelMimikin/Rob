using System.Collections.Generic;
using Framework.Core.Now;
using Models.Models.ExpiringResource;
using Models.Models.PublicId;
using Network.Connection;

namespace Game.Global.Chat
{
	public class PrivateChatContext
	{
		public PublicIdModel PublicIdModel { get; set; }

		public IRoomConnection Room { get; set; }

		public List<IChatMessageSource> Sources { get; set; }

		public ExpiringResourceModel Cooldown { get; set; }

		public INow Now { get; set; }
	}
}
