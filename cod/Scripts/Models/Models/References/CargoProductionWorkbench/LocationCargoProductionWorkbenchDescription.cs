using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.CargoProductionWorkbench
{
	public class LocationCargoProductionWorkbenchDescription : IEquatable<LocationCargoProductionWorkbenchDescription>
	{
		[System.Runtime.CompilerServices.Nullable(1)]
		[CompilerGenerated]
		protected virtual Type EqualityContract
		{
			[System.Runtime.CompilerServices.NullableContext(1)]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		public CargoProductionWorkbenchDescription Description { get; set; }

		public CargoProductionWorkbenchEntityIds EntityIds { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public Vector3 InputInteractPoint { get; set; }

		public InteractDescription InputInteractDescription { get; set; }

		public Vector3[] OutputInteractPointSlots { get; set; }

		public Vector3 LootSpawnPosition { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public LocationCargoProductionWorkbenchDescription(CargoProductionWorkbenchDescription Description, CargoProductionWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InputInteractPoint, InteractDescription InputInteractDescription, Vector3[] OutputInteractPointSlots, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
		{
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[System.Runtime.CompilerServices.NullableContext(1)]
		[CompilerGenerated]
		protected virtual bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator !=(LocationCargoProductionWorkbenchDescription left, LocationCargoProductionWorkbenchDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationCargoProductionWorkbenchDescription left, LocationCargoProductionWorkbenchDescription right)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public virtual bool Equals(LocationCargoProductionWorkbenchDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationCargoProductionWorkbenchDescription([System.Runtime.CompilerServices.Nullable(1)] LocationCargoProductionWorkbenchDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CargoProductionWorkbenchDescription Description, out CargoProductionWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InputInteractPoint, out InteractDescription InputInteractDescription, out Vector3[] OutputInteractPointSlots, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
		{
			Description = null;
			EntityIds = null;
			Position = default(Vector3);
			Orientation = default(Quaternion);
			InputInteractPoint = default(Vector3);
			InputInteractDescription = null;
			OutputInteractPointSlots = null;
			LootSpawnPosition = default(Vector3);
			Obbs = null;
			Aabb = default(AABB);
		}
	}
}
