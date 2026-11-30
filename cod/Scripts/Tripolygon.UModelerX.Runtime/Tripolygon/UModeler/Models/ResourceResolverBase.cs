using System;
using UnityEngine;

namespace Tripolygon.UModeler.Models
{
	public abstract class ResourceResolverBase : IResourceResolver
	{
		protected abstract Object OnResolve(string resourcePath, Type resourceType);

		Object IResourceResolver.Resolve(string resourcePath, Type resourceType)
		{
			return null;
		}
	}
}
