using Framework.Ecs.Message;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Messages.Clan
{
	public class UserChangeSettingsClanMessage : Message
	{
		private readonly IPrimitiveData<ClanEnterTypeDescription> _enterType;

		private readonly IPrimitiveData<ClanLanguageDescription> _language;

		private readonly IPrimitiveData<ClanEmblemDescription> _emblem;

		private readonly IPrimitiveData<string> _description;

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

		public UserChangeSettingsClanMessage(ClanEnterTypeDescription enterType, ClanLanguageDescription language, ClanEmblemDescription emblem, string description)
		{
		}

		public UserChangeSettingsClanMessage()
		{
		}
	}
}
