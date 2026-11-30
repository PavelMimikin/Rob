using DevToDev.Core.External.Tools.Inject.Bindings;

namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal interface IBindingSyntax : IFluentSyntax
	{
		IBinding Binding { get; }
	}
}
