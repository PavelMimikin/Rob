using System;
using UnityEngine;

namespace Utils.InstancedRendering.Indirect;

[Serializable]
public struct InstancedIndirectPackedMatrix(Matrix4x4 m)
{
	public float C0X = 0f;

	public float C0Y = 0f;

	public float C0Z = 0f;

	public float C1X = 0f;

	public float C1Y = 0f;

	public float C1Z = 0f;

	public float C2X = 0f;

	public float C2Y = 0f;

	public float C2Z = 0f;

	public float C3X = 0f;

	public float C3Y = 0f;

	public float C3Z = 0f;
}
