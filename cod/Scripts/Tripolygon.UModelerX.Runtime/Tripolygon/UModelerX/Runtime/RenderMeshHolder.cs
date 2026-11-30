using System;
using UnityEngine;

namespace Tripolygon.UModelerX.Runtime
{
	public class RenderMeshHolder : IDisposable
	{
		private RenderTexture holdTexture;

		public RenderMeshHolder()
		{
		}

		public RenderMeshHolder(RenderTexture setActive)
		{
		}

		void IDisposable.Dispose()
		{
		}
	}
}
