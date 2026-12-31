using System;
using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	public class StaticBatchManager : MonoBehaviour
	{
		[SerializeField]
		private StaticBatchCallType _batchCall;

		private readonly Dictionary<int, StaticBatchCollection> _collections = new Dictionary<int, StaticBatchCollection>();

		private void Awake()
		{
			if (_batchCall == StaticBatchCallType.Awake)
			{
				Batch();
			}
		}

		private void Start()
		{
			if (_batchCall == StaticBatchCallType.Start)
			{
				Batch();
			}
		}

		private void Batch()
		{
			__Rewind.Note("5 part(s) of this method were not recovered: return buffer location not recovered; Frame value used as data (%2449 Add); runtime helper Memcpy not translated; Frame value used as data (%2589 Add)");
			long num = 0L;
			Dictionary<int, StaticBatchCollection>.ValueCollection.Enumerator enumerator = default;
			MeshFilter[] array = UnityEngine.Object.FindObjectsOfType<MeshFilter>();
			if (array.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					Add(array[num2]);
					long num3 = num2 + 1L;
					if (num3 >= array.Length)
					{
						break;
					}
					num2 = num3;
				}
			}
			_collections.Values.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					__Rewind.Effect("__Memcpy(__frame(), &__frame()._currentValue, sizeof(StaticBatchCollection))");
					__Rewind.Opaque<StaticBatchCollection>("__receiver(local6)").Combine();
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}

		private void Add(MeshFilter filter)
		{
			__Rewind.Note("5 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on; Frame value used as data (%3 Add); Frame value used as data (%2365 Add)");
			long num = 0L;
			if (!filter.gameObject.isStatic)
			{
				return;
			}
			filter.GetComponent<Renderer>();
			if (!(__Rewind.Reference<UnityEngine.Object>(num) == null))
			{
				Material sharedMaterial = __Rewind.Opaque<Renderer>("__receiver(local0)").sharedMaterial;
				int instanceID = sharedMaterial.GetInstanceID();
				Dictionary<int, StaticBatchCollection> collections = _collections;
				num = (num & -4294967296L) | (long)((ulong)(uint)instanceID & 0xFFFFFFFFuL);
				if (!collections.ContainsKey((int)__Rewind.Opaque<long>("__frame()")))
				{
					Dictionary<int, StaticBatchCollection> collections2 = _collections;
					StaticBatchCollection value = StaticBatchCollection.Create(instanceID, sharedMaterial, transform);
					num = (num & -4294967296L) | (long)((ulong)(uint)instanceID & 0xFFFFFFFFuL);
					collections2.Add((int)__Rewind.Opaque<long>("__frame()"), value);
				}
				Dictionary<int, StaticBatchCollection> collections3 = _collections;
				_ = collections3[(int)__Rewind.Opaque<long>("__frame()")];
				__Rewind.Opaque<StaticBatchCollection>("__receiver(local0)").Add(filter);
			}
		}
	}
}
