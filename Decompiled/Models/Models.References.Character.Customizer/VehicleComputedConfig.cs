using System.Collections.Generic;
using Framework.Core.Collections;
using Models.Models;
using Models.References.Car;
using Models.References.Helicopter;

namespace Models.References.Character.Customizer;

public class VehicleComputedConfig
{
	private readonly Dictionary<CarSlotDescription, ReadOnly.HashSet<CarDescription>> _carsBySlot;

	private readonly Dictionary<HelicopterSlotDescription, ReadOnly.HashSet<HelicopterDescription>> _helicoptersBySlot;

	private readonly ReadOnly.HashSet<CarDescription> _emptyCars;

	private readonly ReadOnly.HashSet<HelicopterDescription> _emptyHelicopters;

	public int NotFreeCarsCount { get; }

	public int NotFreeHelicoptersCount { get; }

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
