using UnityEngine;

namespace Utils.MeshTransformationTool;

public struct MeshResult
{
	public enum Result
	{
		Completed,
		Cancelled
	}

	public Mesh Mesh;

	public Result OperationResult;

	public static MeshResult Cancelled => default;

	public static MeshResult Completed(Mesh mesh)
	{
		return default;
	}
}
