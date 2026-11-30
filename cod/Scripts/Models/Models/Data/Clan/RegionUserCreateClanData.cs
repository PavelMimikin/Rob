using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.Clan;

namespace Models.Data.Clan
{
	public class RegionUserCreateClanData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEnterTypeDescription> _003CEnterType_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanLanguageDescription> _003CLanguage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<ClanEmblemDescription> _003CEmblem_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<string> _003CDescription_003Ek__BackingField;

		public IPrimitiveData<ClanEnterTypeDescription> EnterType
		{
			[CompilerGenerated]
			get
			{
				return _003CEnterType_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanLanguageDescription> Language
		{
			[CompilerGenerated]
			get
			{
				return _003CLanguage_003Ek__BackingField;
			}
		}

		public IPrimitiveData<ClanEmblemDescription> Emblem
		{
			[CompilerGenerated]
			get
			{
				return _003CEmblem_003Ek__BackingField;
			}
		}

		public IPrimitiveData<string> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}
	}
}
