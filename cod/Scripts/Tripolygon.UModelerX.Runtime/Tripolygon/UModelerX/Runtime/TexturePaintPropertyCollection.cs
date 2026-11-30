using System;
using System.Collections;
using System.Collections.Generic;

namespace Tripolygon.UModelerX.Runtime
{
	public sealed class TexturePaintPropertyCollection : IList<TexturePaintProperty>, ICollection<TexturePaintProperty>, IEnumerable<TexturePaintProperty>, IEnumerable
	{
		private readonly List<TexturePaintProperty> items;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		public TexturePaintProperty this[int index]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public TexturePaintProperty this[string channelName]
		{
			get
			{
				return null;
			}
		}

		public TexturePaintPropertyCollection(List<TexturePaintProperty> propertyList)
		{
		}

		public bool Contains(string channelName)
		{
			return false;
		}

		public bool Remove(string channelName)
		{
			return false;
		}

		public void Insert(int index, TexturePaintProperty item)
		{
		}

		public void Add(TexturePaintProperty item)
		{
		}

		public bool Contains(TexturePaintProperty item)
		{
			return false;
		}

		public bool Remove(TexturePaintProperty item)
		{
			return false;
		}

		public void RemoveAt(int index)
		{
		}

		public int IndexOf(TexturePaintProperty item)
		{
			return 0;
		}

		public void Clear()
		{
		}

		public void CopyTo(TexturePaintProperty[] array, int arrayIndex)
		{
		}

		public void ResolveAll(Func<TexturePaintProperty, TexturePaintProperty> func)
		{
		}

		public void AddRange(IEnumerable<TexturePaintProperty> collection)
		{
		}

		public IEnumerator<TexturePaintProperty> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
