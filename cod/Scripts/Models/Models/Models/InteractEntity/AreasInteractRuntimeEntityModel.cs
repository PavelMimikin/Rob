using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Models.TransformModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity
{
	public class AreasInteractRuntimeEntityModel : IInteractEntityModel, IEquatable<AreasInteractRuntimeEntityModel>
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

		public ITransformModel Transform { get; set; }

		public HashSet<PhysicsBodyId> Bodies { get; set; }

		public IReadOnlyList<OBB> LocalInteractAreas { get; set; }

		public AreasInteractRuntimeEntityModel(IPositionModel PositionModel, ITransformModel Transform, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> LocalInteractAreas)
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
		public static bool operator !=(AreasInteractRuntimeEntityModel left, AreasInteractRuntimeEntityModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(AreasInteractRuntimeEntityModel left, AreasInteractRuntimeEntityModel right)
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
		public virtual bool Equals(AreasInteractRuntimeEntityModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AreasInteractRuntimeEntityModel([System.Runtime.CompilerServices.Nullable(1)] AreasInteractRuntimeEntityModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPositionModel PositionModel, out ITransformModel Transform, out HashSet<PhysicsBodyId> Bodies, out IReadOnlyList<OBB> LocalInteractAreas)
		{
			PositionModel = null;
			Transform = null;
			Bodies = null;
			LocalInteractAreas = null;
		}
	}
}
