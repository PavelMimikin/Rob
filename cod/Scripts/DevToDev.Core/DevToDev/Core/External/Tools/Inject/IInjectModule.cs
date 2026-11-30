using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject
{
	internal interface IInjectModule
	{
		string Name { get; }

		void Load();

		void OnLoad(IBindingRoot root);

		IBindingToSyntax<T> Bind<T>(string key = null);
	}
}
