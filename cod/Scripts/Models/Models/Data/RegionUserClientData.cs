using System.Runtime.CompilerServices;
using Framework.Replication.Data;

namespace Models.Data
{
	public class RegionUserClientData : CompositeData
	{
		[CompilerGenerated]
		private readonly RegionUserCommonPartData _003CCommonPart_003Ek__BackingField;

		[CompilerGenerated]
		private readonly RegionUserClientPartData _003CClientPart_003Ek__BackingField;

		public RegionUserCommonPartData CommonPart
		{
			[CompilerGenerated]
			get
			{
				return _003CCommonPart_003Ek__BackingField;
			}
		}

		public RegionUserClientPartData ClientPart
		{
			[CompilerGenerated]
			get
			{
				return _003CClientPart_003Ek__BackingField;
			}
		}

		public RegionUserClientData()
		{
		}

		public RegionUserClientData(RegionUserCommonPartData commonPart, RegionUserClientPartData clientPart)
		{
		}
	}
}
