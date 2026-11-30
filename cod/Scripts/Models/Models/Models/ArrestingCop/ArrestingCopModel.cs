using Framework.Replication.Data.Primitive;

namespace Models.Models.ArrestingCop
{
	public class ArrestingCopModel
	{
		private readonly IPrimitiveData<string> _name;

		private readonly IPrimitiveData<string> _clanTag;

		private readonly IPrimitiveData<long> _publicId;

		public string Name
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string ClanTag
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long PublicId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public ArrestingCopModel(IPrimitiveData<string> name, IPrimitiveData<string> clanTag, IPrimitiveData<long> publicId)
		{
		}
	}
}
