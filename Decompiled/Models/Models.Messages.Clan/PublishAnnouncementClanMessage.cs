using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;

namespace Models.Messages.Clan;

public class PublishAnnouncementClanMessage : Message
{
	private readonly IPrimitiveData<string> _announcement;

	public string Announcement => null;

	public override string Type => null;

	public PublishAnnouncementClanMessage(string announcement)
	{
	}

	public PublishAnnouncementClanMessage()
	{
	}
}
