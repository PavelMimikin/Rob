using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Tripolygon.UModeler.Models;

internal abstract class DependencyAttributeCollectionBase<A, M> : IEnumerable<(A, M)>, IEnumerable where A : DependencyAttributeBase where M : MemberInfo
{
	[CompilerGenerated]
	private sealed class _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DependencyAttributeCollectionBase<A, M> _003C_003E4__this;

		private (A, M)[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__33(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	protected static readonly AttributeTargets attributeTargets;

	private static readonly A[] emptyAttributes;

	private readonly (A, M)[] items;

	private readonly Dictionary<M, A[]> attributesByMemberInfo;

	public DependencyAttributeCollectionBase<A, M> Parent { get; }

	public Type Type { get; }

	public int Count => 0;

	public int Capacity { get; }

	public int Depth { get; }

	public (A attribute, M memberInfo) this[int index] => default;

	public M[] MemberInfos { get; }

	static DependencyAttributeCollectionBase()
	{
	}

	protected DependencyAttributeCollectionBase(Type type, DependencyAttributeCollectionBase<A, M> parent)
	{
	}

	protected DependencyAttributeCollectionBase(Type type)
	{
	}

	protected abstract void OnValidate(A attribute, M memberInfo);

	protected static bool MethodPredicate(MethodInfo methodInfo)
	{
		return false;
	}

	protected virtual bool Predicate(MemberInfo memberInfo)
	{
		return false;
	}

	protected virtual bool Predicate(A attribute)
	{
		return false;
	}

	protected virtual M[] CreateMemberInfos(Type type, BindingFlags bindingFlags)
	{
		return null;
	}

	private bool Validate(A attribute, M memberInfo)
	{
		return false;
	}

	[IteratorStateMachine(typeof(_003CSystem_002DCollections_002DGeneric_002DIEnumerable_003CSystem_002DValueTuple_003CA_005C_002CM_003E_003E_002DGetEnumerator_003Ed__32<, >))]
	IEnumerator<(A, M)> IEnumerable<(A, M)>.GetEnumerator()
	{
		return null;
	}

	[IteratorStateMachine(typeof(DependencyAttributeCollectionBase<, >._003CSystem_002DCollections_002DIEnumerable_002DGetEnumerator_003Ed__33))]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}
}
internal abstract class DependencyAttributeCollectionBase<A> : DependencyAttributeCollectionBase<A, MemberInfo> where A : DependencyAttributeBase
{
	protected DependencyAttributeCollectionBase(Type type)
		: base((Type)null, (DependencyAttributeCollectionBase<A, MemberInfo>)null)
	{
	}

	protected DependencyAttributeCollectionBase(Type type, DependencyAttributeCollectionBase<A, MemberInfo> parent)
		: base((Type)null, (DependencyAttributeCollectionBase<A, MemberInfo>)null)
	{
	}
}
