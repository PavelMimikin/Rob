using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace System.Text.Json.Serialization.Metadata
{
	internal sealed class FSharpCoreReflectionProxy
	{
		public enum FSharpKind
		{
			Unrecognized = 0,
			Option = 1,
			ValueOption = 2,
			List = 3,
			Set = 4,
			Map = 5,
			Record = 6,
			Union = 7
		}

		public delegate TResult StructGetter<TStruct, TResult>(ref TStruct @this) where TStruct : struct;

		private enum SourceConstructFlags
		{
			None = 0,
			SumType = 1,
			RecordType = 2,
			ObjectType = 3,
			Field = 4,
			Exception = 5,
			Closure = 6,
			Module = 7,
			UnionCase = 8,
			Value = 9,
			KindMask = 31,
			NonPublicRepresentation = 32
		}

		public const string FSharpCoreUnreferencedCodeMessage = "Uses Reflection to access FSharp.Core components at runtime.";

		private static FSharpCoreReflectionProxy s_singletonInstance;

		private const string CompilationMappingAttributeTypeName = "Microsoft.FSharp.Core.CompilationMappingAttribute";

		private readonly Type _compilationMappingAttributeType;

		private readonly MethodInfo _sourceConstructFlagsGetter;

		private readonly Type _fsharpOptionType;

		private readonly Type _fsharpValueOptionType;

		private readonly Type _fsharpListType;

		private readonly Type _fsharpSetType;

		private readonly Type _fsharpMapType;

		private readonly MethodInfo _fsharpListCtor;

		private readonly MethodInfo _fsharpSetCtor;

		private readonly MethodInfo _fsharpMapCtor;

		public static FSharpCoreReflectionProxy Instance
		{
			get
			{
				return null;
			}
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public static bool IsFSharpType(Type type)
		{
			return false;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		private FSharpCoreReflectionProxy(Assembly fsharpCoreAssembly)
		{
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public FSharpKind DetectFSharpKind(Type type)
		{
			return FSharpKind.Unrecognized;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<TFSharpOption, T> CreateFSharpOptionValueGetter<TFSharpOption, T>()
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<TElement, TFSharpOption> CreateFSharpOptionSomeConstructor<TFSharpOption, TElement>()
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public StructGetter<TFSharpValueOption, TElement> CreateFSharpValueOptionValueGetter<TFSharpValueOption, TElement>() where TFSharpValueOption : struct
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<TElement, TFSharpOption> CreateFSharpValueOptionSomeConstructor<TFSharpOption, TElement>()
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<IEnumerable<TElement>, TFSharpList> CreateFSharpListConstructor<TFSharpList, TElement>()
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<IEnumerable<TElement>, TFSharpSet> CreateFSharpSetConstructor<TFSharpSet, TElement>()
		{
			return null;
		}

		[RequiresUnreferencedCode("Uses Reflection to access FSharp.Core components at runtime.")]
		[RequiresDynamicCode("Uses Reflection to access FSharp.Core components at runtime.")]
		public Func<IEnumerable<Tuple<TKey, TValue>>, TFSharpMap> CreateFSharpMapConstructor<TFSharpMap, TKey, TValue>()
		{
			return null;
		}

		private Attribute GetFSharpCompilationMappingAttribute(Type type)
		{
			return null;
		}

		private SourceConstructFlags GetSourceConstructFlags(Attribute compilationMappingAttribute)
		{
			return SourceConstructFlags.None;
		}

		private static Assembly GetFSharpCoreAssembly(Type type)
		{
			return null;
		}

		private static TDelegate CreateDelegate<TDelegate>(MethodInfo methodInfo) where TDelegate : Delegate
		{
			return null;
		}

		private static TMemberInfo EnsureMemberExists<TMemberInfo>(TMemberInfo memberInfo, string memberName) where TMemberInfo : MemberInfo
		{
			return null;
		}
	}
}
