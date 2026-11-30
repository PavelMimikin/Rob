using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.References.Builder;
using Models.References.Interact;

namespace Models.References.CargoExchangeWorkbench
{
	public class LocationCargoExchangeWorkbenchDescription : IEquatable<LocationCargoExchangeWorkbenchDescription>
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

		public CargoExchangeWorkbenchDescription Description { get; set; }

		public CargoExchangeWorkbenchEntityIds EntityIds { get; set; }

		public Vector3 Position { get; set; }

		public Quaternion Orientation { get; set; }

		public Vector3 InteractPoint { get; set; }

		public InteractDescription InteractDescription { get; set; }

		public Vector3 LootSpawnPosition { get; set; }

		public IReadOnlyList<OBB> Obbs { get; set; }

		public AABB Aabb { get; set; }

		public LocationCargoExchangeWorkbenchDescription(CargoExchangeWorkbenchDescription Description, CargoExchangeWorkbenchEntityIds EntityIds, Vector3 Position, Quaternion Orientation, Vector3 InteractPoint, InteractDescription InteractDescription, Vector3 LootSpawnPosition, IReadOnlyList<OBB> Obbs, AABB Aabb)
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
		public static bool operator !=(LocationCargoExchangeWorkbenchDescription left, LocationCargoExchangeWorkbenchDescription right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(LocationCargoExchangeWorkbenchDescription left, LocationCargoExchangeWorkbenchDescription right)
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
		public virtual bool Equals(LocationCargoExchangeWorkbenchDescription other)
		{
			return false;
		}

		[CompilerGenerated]
		protected LocationCargoExchangeWorkbenchDescription([System.Runtime.CompilerServices.Nullable(1)] LocationCargoExchangeWorkbenchDescription original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out CargoExchangeWorkbenchDescription Description, out CargoExchangeWorkbenchEntityIds EntityIds, out Vector3 Position, out Quaternion Orientation, out Vector3 InteractPoint, out InteractDescription InteractDescription, out Vector3 LootSpawnPosition, out IReadOnlyList<OBB> Obbs, out AABB Aabb)
		{
			Description = null;
			EntityIds = null;
			Position = default(Vector3);
			Orientation = default(Quaternion);
			InteractPoint = default(Vector3);
			InteractDescription = null;
			LootSpawnPosition = default(Vector3);
			Obbs = null;
			Aabb = default(AABB);
		}
	}
}
