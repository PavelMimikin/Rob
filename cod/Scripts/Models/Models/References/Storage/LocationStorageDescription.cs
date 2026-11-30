using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.Storage
{
	public class LocationStorageDescription : IEquatable<LocationStorageDescription>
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

		public StorageEntityIds EntityIds { get; set; }

		public StorageDescription Description { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public Vector3 InteractPoint { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public Vector3 LootSpawnPosition { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public LocationStorageDescription(StorageEntityIds EntityIds, StorageDescription Description, InteractDescription InteractDescription, Vector3 InteractPoint, Vector3 Position, Quaternion Orientation, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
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
		public static bool operator !=(LocationStorageDescription left, LocationStorageDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationStorageDescription left, LocationStorageDescription right)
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
		public virtual bool Equals(LocationStorageDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationStorageDescription([System.Runtime.CompilerServices.Nullable(1)] LocationStorageDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out StorageEntityIds EntityIds, out StorageDescription Description, out InteractDescription InteractDescription, out Vector3 InteractPoint, out Vector3 Position, out Quaternion Orientation, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
		{
			EntityIds = null;
			Description = null;
			InteractDescription = null;
			InteractPoint = default(Vector3);
			Position = default(Vector3);
			Orientation = default(Quaternion);
			LootSpawnPosition = default(Vector3);
			Obbs = null;
			Aabb = default(AABB);
		}
	}
}
