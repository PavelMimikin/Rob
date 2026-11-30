using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	[NullableContext(1)]
	[Nullable(0)]
	internal class FSharpUtils
	{
		private static readonly object Lock;

		[Nullable(2)]
		private static FSharpUtils _instance;

		private MethodInfo _ofSeq;

		private Type _mapType;

		public const string FSharpSetTypeName = "FSharpSet`1";

		public const string FSharpListTypeName = "FSharpList`1";

		public const string FSharpMapTypeName = "FSharpMap`2";

		public static FSharpUtils Instance
		{
			get
			{
				return null;
			}
		}

		public Assembly FSharpCoreAssembly { get; private set; }

		[Nullable(new byte[] { 1, 2, 1 })]
		[field: Nullable(new byte[] { 1, 2, 1 })]
		public MethodCall<object, object> IsUnion
		{
			get; [param: Nullable(new byte[] { 1, 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 1, 2, 1 })]
		[field: Nullable(new byte[] { 1, 2, 1 })]
		public MethodCall<object, object> GetUnionCases
		{
			get; [param: Nullable(new byte[] { 1, 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 1, 2, 1 })]
		[field: Nullable(new byte[] { 1, 2, 1 })]
		public MethodCall<object, object> PreComputeUnionTagReader
		{
			get; [param: Nullable(new byte[] { 1, 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 1, 2, 1 })]
		[field: Nullable(new byte[] { 1, 2, 1 })]
		public MethodCall<object, object> PreComputeUnionReader
		{
			get; [param: Nullable(new byte[] { 1, 2, 1 })]
			private set;
		}

		[Nullable(new byte[] { 1, 2, 1 })]
		[field: Nullable(new byte[] { 1, 2, 1 })]
		public MethodCall<object, object> PreComputeUnionConstructor
		{
			get; [param: Nullable(new byte[] { 1, 2, 1 })]
			private set;
		}

		public Func<object, object> GetUnionCaseInfoDeclaringType { get; private set; }

		public Func<object, object> GetUnionCaseInfoName { get; private set; }

		public Func<object, object> GetUnionCaseInfoTag { get; private set; }

		[Nullable(new byte[] { 1, 1, 2 })]
		[field: Nullable(new byte[] { 1, 1, 2 })]
		public MethodCall<object, object> GetUnionCaseInfoFields
		{
			get; [param: Nullable(new byte[] { 1, 1, 2 })]
			private set;
		}

		private FSharpUtils(Assembly fsharpCoreAssembly)
		{
		}

		public static void EnsureInitialized(Assembly fsharpCoreAssembly)
		{
		}

		private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags)
		{
			return null;
		}

		private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName)
		{
			return null;
		}

		public ObjectConstructor<object> CreateSeq(Type t)
		{
			return null;
		}

		public ObjectConstructor<object> CreateMap(Type keyType, Type valueType)
		{
			return null;
		}

		[NullableContext(2)]
		public ObjectConstructor<object> BuildMapCreator<TKey, TValue>()
		{
			return null;
		}
	}
}
