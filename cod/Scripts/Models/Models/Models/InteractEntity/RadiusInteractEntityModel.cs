using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.Models.PositionModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity
{
	public class RadiusInteractEntityModel : IInteractEntityModel, IEquatable<RadiusInteractEntityModel>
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

		public IPositionModel PositionModel { get; set; }

		public HashSet<PhysicsBodyId> Bodies { get; set; }

		public float InteractMaxDistance { get; set; }

		public float InteractMaxSqrDistance { get; set; }

		public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance, float InteractMaxSqrDistance)
		{
		}

		public RadiusInteractEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, float InteractMaxDistance)
		{
		}

		public Vector3 GetPosition()
		{
			return default(Vector3);
		}

		public bool CheckInteractArea(Vector3 position)
		{
			return false;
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
		public static bool operator !=(RadiusInteractEntityModel left, RadiusInteractEntityModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(RadiusInteractEntityModel left, RadiusInteractEntityModel right)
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
		public virtual bool Equals(RadiusInteractEntityModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected RadiusInteractEntityModel([System.Runtime.CompilerServices.Nullable(1)] RadiusInteractEntityModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId> Bodies, out float InteractMaxDistance, out float InteractMaxSqrDistance)
		{
			PositionModel = null;
			Bodies = null;
			InteractMaxDistance = default(float);
			InteractMaxSqrDistance = default(float);
		}
	}
}
