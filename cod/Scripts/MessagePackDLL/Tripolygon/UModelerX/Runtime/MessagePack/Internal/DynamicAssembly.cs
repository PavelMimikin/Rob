using System;
using System.Reflection;
using System.Reflection.Emit;

namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal
{
	internal class DynamicAssembly
	{
		private readonly AssemblyBuilder assemblyBuilder;

		private readonly ModuleBuilder moduleBuilder;

		private readonly object gate;

		public DynamicAssembly(string moduleName)
		{
		}

		public TypeBuilder DefineType(string name, TypeAttributes attr)
		{
			return null;
		}

		public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent)
		{
			return null;
		}

		public TypeBuilder DefineType(string name, TypeAttributes attr, Type parent, Type[] interfaces)
		{
			return null;
		}
	}
}
