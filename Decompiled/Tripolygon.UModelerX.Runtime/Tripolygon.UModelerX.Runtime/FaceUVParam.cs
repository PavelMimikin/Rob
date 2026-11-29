using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime;

[Serializable]
public struct FaceUVParam
{
	public enum FaceUVParamType
	{
		Box,
		Cylinder,
		Sphere,
		Triplanar,
		Planar
	}

	[SerializeField]
	public FaceUVParamType uvParamType;

	[SerializeField]
	public int uvChannel;

	[SerializeField]
	public Vector2 uvScale;

	[SerializeField]
	public Vector2 uvShift;

	[SerializeField]
	public float uvRotation;

	[SerializeField]
	public float uvFloatParameter1;
}
