using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data.Settlement
{
	public class ClanBonusData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<float> _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;

		public IPrimitiveData<float> LaunderingDirtyCashPerPeriodModifier
		{
			[CompilerGenerated]
			get
			{
				return _003CLaunderingDirtyCashPerPeriodModifier_003Ek__BackingField;
			}
		}
	}
}
