using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data;

namespace Models.Models.RegionConnection
{
	public class RegionConnectionModel
	{
		private readonly IPrimitiveData<string> _host;

		private readonly IPrimitiveData<int> _port;

		private readonly IPrimitiveData<string> _token;

		[CompilerGenerated]
		private readonly IData _003CData_003Ek__BackingField;

		public string Host
		{
			get
			{
				return null;
			}
		}

		public int Port
		{
			get
			{
				return 0;
			}
		}

		public string Token
		{
			get
			{
				return null;
			}
		}

		public IData Data
		{
			[CompilerGenerated]
			get
			{
				return _003CData_003Ek__BackingField;
			}
		}

		public RegionConnectionModel(RegionConnectionData data)
		{
		}

		public void Set(string host, int port, string token)
		{
		}

		public void Unset()
		{
		}
	}
}
