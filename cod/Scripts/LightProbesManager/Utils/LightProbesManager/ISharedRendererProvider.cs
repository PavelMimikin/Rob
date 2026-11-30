using System.Collections.Generic;
using UnityEngine;

namespace Utils.LightProbesManager
{
	public interface ISharedRendererProvider
	{
		static readonly List<Renderer> ReusedRenderersList;

		List<Renderer> GetRenderers();

		static ISharedRendererProvider()
		{
		}
	}
}
