using System.Runtime.CompilerServices;
using Framework.Replication.Data;
using Framework.Replication.Data.Primitive;
using Models.Data.Car;

namespace Models.Data.Vehicle
{
	public class CharacterChangedCarUpgradesData : CompositeData
	{
		[CompilerGenerated]
		private readonly CarUpgradesSlotsData _003CCarUpgradesSlots_003Ek__BackingField;

		[CompilerGenerated]
		private readonly IPrimitiveData<bool> _003CHasChanges_003Ek__BackingField;

		public CarUpgradesSlotsData CarUpgradesSlots
		{
			[CompilerGenerated]
			get
			{
				return _003CCarUpgradesSlots_003Ek__BackingField;
			}
		}

		public IPrimitiveData<bool> HasChanges
		{
			[CompilerGenerated]
			get
			{
				return _003CHasChanges_003Ek__BackingField;
			}
		}
	}
}
