using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Models.MathUtils;
using Models.Models.PositionModel;
using Models.Physics.PhysicsBodies;

namespace Models.Models.InteractEntity
{
	public class AreasInteractStaticEntityModel : IInteractEntityModel, IEquatable<AreasInteractStaticEntityModel>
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

		public IReadOnlyList<OBB> InteractAreas { get; set; }

		public AreasInteractStaticEntityModel(IPositionModel PositionModel, HashSet<PhysicsBodyId> Bodies, IReadOnlyList<OBB> InteractAreas)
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
		public static bool operator !=(AreasInteractStaticEntityModel left, AreasInteractStaticEntityModel right)
		{
			return false;
		}

		[System.Runtime.CompilerServices.NullableContext(2)]
		[CompilerGenerated]
		public static bool operator ==(AreasInteractStaticEntityModel left, AreasInteractStaticEntityModel right)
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
		public virtual bool Equals(AreasInteractStaticEntityModel other)
		{
			return false;
		}

		[CompilerGenerated]
		protected AreasInteractStaticEntityModel([System.Runtime.CompilerServices.Nullable(1)] AreasInteractStaticEntityModel original)
		{
		}

		[CompilerGenerated]
		public void Deconstruct(out IPositionModel PositionModel, out HashSet<PhysicsBodyId> Bodies, out IReadOnlyList<OBB> InteractAreas)
		{
			PositionModel = null;
			Bodies = null;
			InteractAreas = null;
		}
	}
}
