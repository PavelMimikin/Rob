using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;

namespace Models.Data
{
	public class HitData : CompositeData
	{
		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDamage_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsHead_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsArmor_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CIsGrenade_003Ek__BackingField;

		public IPrimitiveData<int> Damage
		{
			[CompilerGenerated]
			get
			{
				return _003CDamage_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsHead
		{
			[CompilerGenerated]
			get
			{
				return _003CIsHead_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsArmor
		{
			[CompilerGenerated]
			get
			{
				return _003CIsArmor_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> IsGrenade
		{
			[CompilerGenerated]
			get
			{
				return _003CIsGrenade_003Ek__BackingField;
			}
		}
	}
}
