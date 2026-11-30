using System;
using System.Runtime.CompilerServices;
using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject.Bindings
{
	internal class BindingBuilder<T> : IBindingBuilder<T>, IBindingToSyntax<T>, IBindingSyntax, IFluentSyntax, IBindingInSyntax<T>
	{
		[CompilerGenerated]
		private readonly IBinding _003CBinding_003Ek__BackingField;

		public IBinding Binding
		{
			[CompilerGenerated]
			get
			{
				return _003CBinding_003Ek__BackingField;
			}
		}

		public BindingBuilder(IBinding binding)
		{
		}

		public IBindingInSyntax<T> ToSelf(Func<IResolutionRoot, T> expression)
		{
			return null;
		}

		public IBindingInSyntax<T> To<TImplementation>(Func<IResolutionRoot, TImplementation> expression) where TImplementation : T
		{
			return null;
		}

		public void To<TImplementation>(TImplementation instance) where TImplementation : T
		{
		}

		public void InSingletonScope()
		{
		}

		public void InTransientScope()
		{
		}

		Type IFluentSyntax.GetType()
		{
			return null;
		}
	}
}
