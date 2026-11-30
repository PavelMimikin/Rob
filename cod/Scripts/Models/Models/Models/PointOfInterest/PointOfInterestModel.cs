using System.Runtime.CompilerServices;
using Framework.Replication.Data.Primitive;
using Models.Data;
using Models.References.PointOfInterest;

namespace Models.Models.PointOfInterest
{
	public class PointOfInterestModel
	{
		private readonly IPrimitiveData<long> _cooldownEndTsData;

		private readonly IPrimitiveData<bool> _damageSoundToggleData;

		private readonly IPrimitiveData<bool> _itemSoundToggleData;

		private long _lastItemSoundTickIndex;

		private long _lastDamageSoundTickIndex;

		[CompilerGenerated]
		private readonly LocationPointOfInterestDescription _003CDescription_003Ek__BackingField;

		public LocationPointOfInterestDescription Description
		{
			[CompilerGenerated]
			get
			{
				return _003CDescription_003Ek__BackingField;
			}
		}

		public long CooldownEndTs
		{
			get
			{
				return 0L;
			}
		}

		public bool DamageSoundToggle
		{
			get
			{
				return false;
			}
		}

		public bool ItemSoundToggle
		{
			get
			{
				return false;
			}
		}

		public PointOfInterestModel(PointOfInterestData data)
		{
		}

		public bool IsOnCooldown(long now)
		{
			return false;
		}

		public void SetCooldownEndTs(long cooldownEndTs)
		{
		}

		public void ToggleItemSound(long tickIndex)
		{
		}

		public void ToggleDamageSound(long tickIndex)
		{
		}
	}
}
