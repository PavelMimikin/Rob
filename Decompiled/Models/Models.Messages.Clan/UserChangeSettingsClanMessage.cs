using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Messages.Clan;

public class UserChangeSettingsClanMessage : Message
{
	private readonly IPrimitiveData<ClanEnterTypeDescription> _enterType;

	private readonly IPrimitiveData<ClanLanguageDescription> _language;

	private readonly IPrimitiveData<ClanEmblemDescription> _emblem;

	private readonly IPrimitiveData<string> _description;

	public ClanEnterTypeDescription EnterType => null;

	public ClanLanguageDescription Language => null;

	public ClanEmblemDescription Emblem => null;

	public string Description => null;

	public override string Type => null;

	public UserChangeSettingsClanMessage(ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description)
	{
	}

	public UserChangeSettingsClanMessage()
	{
	}
}
