using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.CryptoFarm;

namespace Models.Data.Settlement.CryptoWorkbench
{
	public class CryptoWorkbenchVideoCardData : CompositeData
	{
		[CompilerGenerated]
		private readonly ReferenceData<VideoCardDescription> _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<int> _003CDurability_003Ek__BackingField;

		public ReferenceData<VideoCardDescription> Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<int> Durability
		{
			[CompilerGenerated]
			get
			{
				return _003CDurability_003Ek__BackingField;
			}
		}
	}
}
