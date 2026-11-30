using DevToDev.Core.External.Tools.Inject.Syntax;

namespace DevToDev.Core.External.Tools.Inject
{
	internal abstract class InjectModule : IInjectModule
	{
		protected internal IBindingRoot BindingRoot { get; private set; }

		public string Name
		{
			get
			{
				return null;
			}
		}

		public abstract void Load();

		public void OnLoad(IBindingRoot bindingRoot)
		{
		}

		public IBindingToSyntax<T> Bind<T>(string key = null)
		{
			return null;
		}
	}
}
