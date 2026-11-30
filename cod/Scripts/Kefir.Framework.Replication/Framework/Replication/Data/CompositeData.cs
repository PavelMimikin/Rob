using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Framework.Replication.Provider.Data;
using Framework.Replication.Visitor.Data;

namespace Framework.Replication.Data
{
	[System.Runtime.CompilerServices.NullableContext(1)]
	[System.Runtime.CompilerServices.Nullable(0)]
	public class CompositeData : IData, ICompositeDataProvider<IData>
	{
		private readonly List<string> _keys;

		private readonly List<IData> _items;

		int ICompositeDataProvider<IData>.Count
		{
			get
			{
				return 0;
			}
		}

		IData ICompositeDataProvider<IData>.this[int index]
		{
			get
			{
				return null;
			}
		}

		protected CompositeData()
		{
		}

		protected T Add<T>(string key, T data) where T : IData
		{
			return default(T);
		}

		string ICompositeDataProvider<IData>.GetKey(int index)
		{
			return null;
		}

		public TOut Visit<TIn, TOut>(IInOutDataVisitor<TIn, TOut> visitor, TIn arg)
		{
			return default(TOut);
		}

		public void Visit<TIn>(IInDataVisitor<TIn> visitor, TIn arg)
		{
		}

		public TOut Visit<TOut>(IOutDataVisitor<TOut> visitor)
		{
			return default(TOut);
		}
	}
}
