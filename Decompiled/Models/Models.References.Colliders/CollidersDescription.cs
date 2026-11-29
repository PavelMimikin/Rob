using System;
using Models.Physics.Shapes.Data.Hull;
using References.Attributes;

namespace Models.References.Colliders;

[BinarySerializable]
public class CollidersDescription
{
	public BoxColliderDescription[] Boxes { get; }

	public TriangleColliderDescription[] Triangles { get; }

	public CapsuleColliderDescription[] Capsules { get; }

	public HullColliderDescription[] Hulls { get; }

	public HullShapeData[] HullData { get; }

	public ReadOnlySpan<BoxColliderDescription> BoxesSpan
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ReadOnlySpan<TriangleColliderDescription> TrianglesSpan
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ReadOnlySpan<CapsuleColliderDescription> CapsulesSpan
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ReadOnlySpan<HullColliderDescription> HullsSpan
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public ReadOnlySpan<HullShapeData> HullDataSpan
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			return default;
		}
	}

	public CollidersDescription(BoxColliderDescription[] boxes, TriangleColliderDescription[] triangles, CapsuleColliderDescription[] capsules, HullColliderDescription[] hulls, HullShapeData[] hullData)
	{
	}
}
