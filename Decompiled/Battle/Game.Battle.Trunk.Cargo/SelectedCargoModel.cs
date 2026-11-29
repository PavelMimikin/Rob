using System.Runtime.CompilerServices;
using Models.References.Cargo;
using UnityEngine;

namespace Game.Battle.Trunk.Cargo;

public class SelectedCargoModel
{
	public CargoDescription Cargo { get; private set; }

	public Vector2 Size
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public void SetCargo(CargoDescription cargo, Vector2 size)
	{
	}

	public void Clear()
	{
	}
}
