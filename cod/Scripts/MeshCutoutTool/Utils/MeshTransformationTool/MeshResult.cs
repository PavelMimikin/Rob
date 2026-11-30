using UnityEngine;

namespace Utils.MeshTransformationTool
{
	public struct MeshResult
	{
		public enum Result
		{
			Completed = 0,
			Cancelled = 1
		}

		public Mesh Mesh;

		public Result OperationResult;

		public static MeshResult Cancelled
		{
			get
			{
				return default(MeshResult);
			}
		}

		public static MeshResult Completed(Mesh mesh)
		{
			return default(MeshResult);
		}
	}
}
