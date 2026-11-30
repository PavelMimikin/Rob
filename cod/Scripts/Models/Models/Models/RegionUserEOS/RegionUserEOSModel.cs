using Framework.Replication.Data.Primitive;

namespace Models.Models.RegionUserEOS
{
	public class RegionUserEOSModel
	{
		private readonly IPrimitiveData<bool> _isRequesting;

		private readonly IPrimitiveData<string> _productUserId;

		private readonly IPrimitiveData<long> _setProductUserIdCooldownEndTs;

		public bool IsRequesting
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string ProductUserId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public long SetProductUserIdCooldownEndTs
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		public RegionUserEOSModel(IPrimitiveData<bool> isRequesting, IPrimitiveData<string> productUserId, IPrimitiveData<long> setProductUserIdCooldownEndTs)
		{
		}
	}
}
