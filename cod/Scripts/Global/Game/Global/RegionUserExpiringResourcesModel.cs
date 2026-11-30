using System.Runtime.CompilerServices;
using Models.Data;
using Models.Models.ExpiringResource;

namespace Game.Global
{
	public class RegionUserExpiringResourcesModel
	{
		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CGetRealmsList_003Ek__BackingField;

		[CompilerGenerated]
		private readonly ExpiringResourceModel _003CSearchRealmById_003Ek__BackingField;

		public ExpiringResourceModel GetRealmsList
		{
			[CompilerGenerated]
			get
			{
				return _003CGetRealmsList_003Ek__BackingField;
			}
		}

		public ExpiringResourceModel SearchRealmById
		{
			[CompilerGenerated]
			get
			{
				return _003CSearchRealmById_003Ek__BackingField;
			}
		}

		public RegionUserExpiringResourcesModel(RegionUserClientData data)
		{
		}
	}
}
