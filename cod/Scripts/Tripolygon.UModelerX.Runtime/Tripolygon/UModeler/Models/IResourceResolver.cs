using System;
using UnityEngine;

namespace Tripolygon.UModeler.Models
{
	public interface IResourceResolver
	{
		Object Resolve(string resourcePath, Type resourceType);
	}
}
