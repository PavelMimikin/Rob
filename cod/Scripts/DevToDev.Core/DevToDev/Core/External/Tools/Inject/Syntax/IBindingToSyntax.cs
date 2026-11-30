using System;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal interface IBindingToSyntax<T> : IBindingSyntax, IFluentSyntax
	{
		IBindingInSyntax<T> ToSelf(Func<IResolutionRoot, T> expression);

		IBindingInSyntax<T> To<TImplementation>(Func<IResolutionRoot, TImplementation> expression) where TImplementation : T;

		void To<TImplementation>(TImplementation instance) where TImplementation : T;
	}
}
