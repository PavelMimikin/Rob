using System;
using UnityEngine;

namespace Tripolygon.UModeler.Models
{
	public static class ResourceUtility
	{
		private static readonly IResourceResolver[] resolvers;

		static ResourceUtility()
		{
		}

		public static Object Load(string resourcePath, Type resourceType)
		{
			return null;
		}

		public static T Load<T>(string resourcePath) where T : Object
		{
			return default(T);
		}
	}
}
