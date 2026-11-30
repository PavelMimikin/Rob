using Framework.Replication.Data.Primitive;

namespace Models.Models.Rename
{
	public class RenameModel
	{
		private readonly IPrimitiveData<string> _newNickname;

		public bool IsActive
		{
			get
			{
				return false;
			}
		}

		public string Nickname
		{
			get
			{
				return null;
			}
		}

		public RenameModel(IPrimitiveData<string> newNickname)
		{
		}

		public void Set(string nickname)
		{
		}

		public void Unset()
		{
		}
	}
}
