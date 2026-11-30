using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Framework.Replication.Data.Dictionary;
using Models.Data.Party;
using Models.Models.PartyVehicle;
using Models.References.Vehicle;

namespace Models.Models.PartyVehicles
{
	public class PartyVehiclesModel
	{
		[CompilerGenerated]
		private sealed class _003CGetAllVehicles_003Ed__6 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private int _003C_003E2__current;

			private int _003C_003El__initialThreadId;

			public PartyVehiclesModel _003C_003E4__this;

			private Dictionary<long, PartyVehicleData>.ValueCollection.Enumerator _003C_003E7__wrap1;

			int IEnumerator<int>.Current
			{
				[DebuggerHidden]
				get
				{
					return 0;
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
			public _003CGetAllVehicles_003Ed__6(int _003C_003E1__state)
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

			private void _003C_003Em__Finally1()
			{
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			[DebuggerHidden]
			IEnumerator<int> IEnumerable<int>.GetEnumerator()
			{
				return null;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}
		}

		private readonly DictionaryData<long, PartyVehicleData> _data;

		public int Count
		{
			get
			{
				return 0;
			}
		}

		public PartyVehiclesModel(DictionaryData<long, PartyVehicleData> data)
		{
		}

		public PartyVehicleModel Add(long publicId, int entityId, VehicleTypeDescription type)
		{
			return null;
		}

		public void Remove(long publicId)
		{
		}

		[IteratorStateMachine(typeof(_003CGetAllVehicles_003Ed__6))]
		public IEnumerable<int> GetAllVehicles()
		{
			return null;
		}

		public Dictionary<long, PartyVehicleData>.KeyCollection GetAllVehicleOwnerPublicIds()
		{
			return null;
		}
	}
}
