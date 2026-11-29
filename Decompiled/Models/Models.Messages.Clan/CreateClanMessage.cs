using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Messages.Clan;

public class CreateClanMessage : Message
{
	private readonly IPrimitiveData<string> _name;

	private readonly IPrimitiveData<string> _tag;

	private readonly IPrimitiveData<ClanEnterTypeDescription> _enterType;

	private readonly IPrimitiveData<ClanLanguageDescription> _language;

	private readonly IPrimitiveData<ClanEmblemDescription> _emblem;

	private readonly IPrimitiveData<string> _description;

	public string Name => null;

	public string Tag => null;

	public ClanEnterTypeDescription EnterType => null;

	public ClanLanguageDescription Language => null;

	public ClanEmblemDescription Emblem => null;

	public string Description => null;

	public override string Type => null;

	public CreateClanMessage(string name, string tag, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description)
	{
	}

	public CreateClanMessage()
	{
	}
}
