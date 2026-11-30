using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Core.Collections;
using Models.Models;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.References.Character.Customizer
{
	public class VehicleComputedConfig
	{
		private readonly Dictionary<CarSlotDescription, ReadOnly.HashSet<CarDescription>> _carsBySlot;

		private readonly Dictionary<HelicopterSlotDescription, ReadOnly.HashSet<HelicopterDescription>> _helicoptersBySlot;

		private readonly ReadOnly.HashSet<CarDescription> _emptyCars;

		private readonly ReadOnly.HashSet<HelicopterDescription> _emptyHelicopters;

		[CompilerGenerated]
		private readonly int _003CNotFreeCarsCount_003Ek__BackingField;

		[CompilerGenerated]
		private readonly int _003CNotFreeHelicoptersCount_003Ek__BackingField;

		public int NotFreeCarsCount
		{
			[CompilerGenerated]
			get
			{
				return _003CNotFreeCarsCount_003Ek__BackingField;
			}
		}

		public int NotFreeHelicoptersCount
		{
			[CompilerGenerated]
			get
			{
				return _003CNotFreeHelicoptersCount_003Ek__BackingField;
			}
		}

		public VehicleComputedConfig(global::Models.Models.References references)
		{
		}

		public ReadOnly.HashSet<CarDescription> GetCarsBySlot(CarSlotDescription carSlotDescription)
		{
			return null;
		}

		public ReadOnly.HashSet<HelicopterDescription> GetHelicoptersBySlot(HelicopterSlotDescription helicopterSlotDescription)
		{
			return null;
		}
	}
}
