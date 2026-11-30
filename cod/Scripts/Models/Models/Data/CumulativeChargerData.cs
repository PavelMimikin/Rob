using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class CumulativeChargerData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CChargeReady_003Ek__BackingField;

		public IPrimitiveData<bool> ChargeReady
		{
			[CompilerGenerated]
			get
			{
				return _003CChargeReady_003Ek__BackingField;
			}
		}
	}
}
