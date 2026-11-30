using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.CargoInventory;
using Models.References.Interact;

namespace Models.References.Shelving
{
	public class LocationShelvingDescription : IEquatable<LocationShelvingDescription>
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

		public int EntityId { get; set; }

		public ShelvingDescription Description { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public Vector3 LootSpawnPosition { get; set; }

		public IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public LocationShelvingDescription(int EntityId, ShelvingDescription Description, Vector3 Position, Quaternion Orientation, Vector3 LootSpawnPosition, IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds, IReadOnlyList<OBB> Obbs, AABB Aabb, Vector3 InteractPoint, InteractDescription InteractDescription)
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
		public static bool operator !=(LocationShelvingDescription left, LocationShelvingDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationShelvingDescription left, LocationShelvingDescription right)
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
		public virtual bool Equals(LocationShelvingDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationShelvingDescription([System.Runtime.CompilerServices.Nullable(1)] LocationShelvingDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out int EntityId, out ShelvingDescription Description, out Vector3 Position, out Quaternion Orientation, out Vector3 LootSpawnPosition, out IReadOnlyDictionary<CargoInventorySlotDescription, int> SlotEntityIds, out IReadOnlyList<OBB> Obbs, out AABB Aabb, out Vector3 InteractPoint, out InteractDescription InteractDescription)
		{
			EntityId = default(int);
			Description = null;
			Position = default(Vector3);
			Orientation = default(Quaternion);
			LootSpawnPosition = default(Vector3);
			SlotEntityIds = null;
			Obbs = null;
			Aabb = default(AABB);
			InteractPoint = default(Vector3);
			InteractDescription = null;
		}
	}
}
