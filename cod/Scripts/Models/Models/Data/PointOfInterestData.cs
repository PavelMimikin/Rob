using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.References.PointOfInterest;

namespace Models.Data
{
	public class PointOfInterestData : CompositeData
	{
		[CompilerGenerated]
		private readonly LocationPointOfInterestDescription _003CDescription_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<long> _003CCooldownEndTs_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CDamageSoundToggle_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CItemSoundToggle_003Ek__BackingField;

		public LocationPointOfInterestDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public IPrimitiveData<long> CooldownEndTs
		{
			[CompilerGenerated]
			get
			{
				return _003CCooldownEndTs_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> DamageSoundToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CDamageSoundToggle_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> ItemSoundToggle
		{
			[CompilerGenerated]
			get
			{
				return _003CItemSoundToggle_003Ek__BackingField;
			}
		}

		public PointOfInterestData(LocationPointOfInterestDescription description)
		{
		}
	}
}
