using System;
using System.Collections.Generic;
using System.Reflection;

namespace Tripolygon.UModelerX.Runtime
{
	public static class UMXAssemblyTypeCache
	{
		private static readonly object _lock;

		private static Assembly[] _assemblies;

		private static Type[] _allTypes;

		private static Dictionary<string, Type> _typeByFullName;

		static UMXAssemblyTypeCache()
		{
		}

		private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
		{
		}

		public static void Invalidate()
		{
		}

		public static Type FindType(string fullName)
		{
			return null;
		}

		private static Assembly[] GetAssembliesNoLock()
		{
			return null;
		}

		private static Type[] GetAllTypesNoLock()
		{
			return null;
		}
	}
}
