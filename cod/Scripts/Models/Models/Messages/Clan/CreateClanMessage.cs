using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Messages.Clan
{
	public class CreateClanMessage : Message
	{
		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _tag;

		private readonly IPrimitiveData<ClanEnterTypeDescription> _enterType;

		private readonly IPrimitiveData<ClanLanguageDescription> _language;

		private readonly IPrimitiveData<ClanEmblemDescription> _emblem;

		private readonly IPrimitiveData<string> _description;

		public string Name
		{
			get
			{
				return null;
			}
		}

		public string Tag
		{
			get
			{
				return null;
			}
		}

		public ClanEnterTypeDescription EnterType
		{
			get
			{
				return null;
			}
		}

		public ClanLanguageDescription Language
		{
			get
			{
				return null;
			}
		}

		public ClanEmblemDescription Emblem
		{
			get
			{
				return null;
			}
		}

		public string Description
		{
			get
			{
				return null;
			}
		}

		public override string Type
		{
			get
			{
				return null;
			}
		}

		public CreateClanMessage(string name, string tag, ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description)
		{
		}

		public CreateClanMessage()
		{
		}
	}
}
