using DevToDev.Core.Internal.Backends;
using Newtonsoft.Json.Linq;

namespace DevToDev.Core.Internal.Storages.Entries
{
	internal sealed class PackageEntry : DbModel
	{
		public long UserId
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public JObject Json
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Uuid
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public Package ToPackage()
		{
			return null;
		}
	}
}
