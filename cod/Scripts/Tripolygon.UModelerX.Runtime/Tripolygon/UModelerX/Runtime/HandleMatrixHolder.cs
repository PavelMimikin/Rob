using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class HandleMatrixHolder : IDisposable
	{
		private IHandles handles;

		private Matrix4x4 matrix;

		public HandleMatrixHolder(IHandles inHandles)
		{
		}

		public HandleMatrixHolder(IHandles inHandles, Matrix4x4 pushMatrix)
		{
		}

		public void Dispose()
		{
		}
	}
}
