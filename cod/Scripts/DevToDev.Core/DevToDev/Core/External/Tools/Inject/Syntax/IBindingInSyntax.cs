namespace DevToDev.Core.External.Tools.Inject.Syntax
{
	internal interface IBindingInSyntax<T> : IBindingSyntax, IFluentSyntax
	{
		void InSingletonScope();

		void InTransientScope();
	}
}
