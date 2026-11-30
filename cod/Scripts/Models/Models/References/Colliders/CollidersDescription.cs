using System;
using System.Runtime.CompilerServices;
using Models.Physics.Shapes.Data.Hull;
using References.Attributes;

namespace Models.References.Colliders
{
	[BinarySerializable]
	public class CollidersDescription
	{
		[CompilerGenerated]
		private readonly BoxColliderDescription[] _003CBoxes_003Ek__BackingField;

		[CompilerGenerated]
		private readonly TriangleColliderDescription[] _003CTriangles_003Ek__BackingField;

		[CompilerGenerated]
		private readonly CapsuleColliderDescription[] _003CCapsules_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HullColliderDescription[] _003CHulls_003Ek__BackingField;

		[CompilerGenerated]
		private readonly HullShapeData[] _003CHullData_003Ek__BackingField;

		public BoxColliderDescription[] Boxes
		{
			[CompilerGenerated]
			get
			{
				return _003CBoxes_003Ek__BackingField;
			}
		}

		public TriangleColliderDescription[] Triangles
		{
			[CompilerGenerated]
			get
			{
				return _003CTriangles_003Ek__BackingField;
			}
		}

		public CapsuleColliderDescription[] Capsules
		{
			[CompilerGenerated]
			get
			{
				return _003CCapsules_003Ek__BackingField;
			}
		}

		public HullColliderDescription[] Hulls
		{
			[CompilerGenerated]
			get
			{
				return _003CHulls_003Ek__BackingField;
			}
		}

		public HullShapeData[] HullData
		{
			[CompilerGenerated]
			get
			{
				return _003CHullData_003Ek__BackingField;
			}
		}

		public ReadOnlySpan<BoxColliderDescription> BoxesSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<BoxColliderDescription>);
			}
		}

		public ReadOnlySpan<TriangleColliderDescription> TrianglesSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<TriangleColliderDescription>);
			}
		}

		public ReadOnlySpan<CapsuleColliderDescription> CapsulesSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<CapsuleColliderDescription>);
			}
		}

		public ReadOnlySpan<HullColliderDescription> HullsSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<HullColliderDescription>);
			}
		}

		public ReadOnlySpan<HullShapeData> HullDataSpan
		{
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				return default(ReadOnlySpan<HullShapeData>);
			}
		}

		public CollidersDescription(BoxColliderDescription[] boxes, TriangleColliderDescription[] triangles, CapsuleColliderDescription[] capsules, HullColliderDescription[] hulls, HullShapeData[] hullData)
		{
		}
	}
}
