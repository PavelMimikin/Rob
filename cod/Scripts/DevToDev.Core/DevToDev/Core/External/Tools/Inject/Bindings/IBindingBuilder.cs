using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject.Bindings
{
	internal interface IBindingBuilder<T> : IBindingToSyntax<T>, IBindingSyntax, IFluentSyntax, IBindingInSyntax<T>
	{
	}
}
