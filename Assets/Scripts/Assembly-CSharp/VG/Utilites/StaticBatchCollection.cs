using System.Collections.Generic;
using UnityEngine;

namespace VG.Utilites
{
	[AddComponentMenu("")]
	[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
	public class StaticBatchCollection : MonoBehaviour
	{
		private readonly List<MeshFilter> _objects = new List<MeshFilter>();

		public int Id { get; private set; }

		public static StaticBatchCollection Create(int id, Material material, Transform parent)
		{
			__Rewind.Note("1 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			long num = 0L;
			string text = material.name + " objects";
			GameObject gameObject = new GameObject(text);
			StaticBatchCollection staticBatchCollection = gameObject.AddComponent<StaticBatchCollection>();
			staticBatchCollection.Id = id;
			staticBatchCollection.GetComponent<Renderer>();
			__Rewind.Opaque<Renderer>("__receiver(local3)").material = material;
			staticBatchCollection.transform.parent = parent;
			return staticBatchCollection;
		}

		public void Add(MeshFilter filter)
		{
			_objects.Add(filter);
		}

		public void Combine()
		{
			//IL_0064: Expected I4, but got I8
			//IL_008c: Expected I4, but got I8
			//IL_00bf: Expected I4, but got I8
			//IL_00e8: Expected I4, but got I8
			__Rewind.Note("6 part(s) of this method were not recovered: an instance method called on an object of a type it cannot be called on");
			Matrix4x4 matrix4x = default;
			long bits = 0L;
			int count = _objects.Count;
			if (count > 1)
			{
				CombineInstance[] array = new CombineInstance[count];
				if (array.Length >= 1)
				{
					long num = 0L;
					while (true)
					{
						_ = _objects[(int)num];
						array[num].mesh = __Rewind.Opaque<MeshFilter>("__receiver((conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m00))) | (conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m10))) << 32)))").sharedMesh;
						_ = _objects[(int)num];
						matrix4x = __Rewind.Opaque<Component>("__receiver((conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m00))) | (conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m10))) << 32)))").transform.localToWorldMatrix;
						Matrix4x4 matrix4x2 = matrix4x;
						array[num].transform = matrix4x2;
						_ = _objects[(int)num];
						__Rewind.Opaque<Component>("__receiver(local6)").GetComponent<MeshFilter>();
						Object.Destroy(__Rewind.Reference<Object>(bits));
						_ = _objects[(int)num];
						__Rewind.Opaque<Component>("__receiver(local6)").GetComponent<Renderer>();
						Object.Destroy(__Rewind.Reference<Object>(bits));
						long num2 = num + 1L;
						if (num2 >= array.Length)
						{
							break;
						}
						num = num2;
					}
				}
				Mesh mesh = new Mesh();
				GetComponent<Renderer>();
				mesh.name = __Rewind.Opaque<Renderer>("__receiver((conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m00))) | (conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m10))) << 32)))").sharedMaterial.name + " mesh";
				mesh.CombineMeshes(array, mergeSubMeshes: true, useMatrices: true);
				GetComponent<MeshFilter>();
				__Rewind.Opaque<MeshFilter>("__receiver((conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m00))) | (conv.u8(conv.u4(BitConverter.SingleToInt32Bits(local4.m10))) << 32)))").mesh = mesh;
			}
			else
			{
				Object.Destroy(gameObject);
			}
		}
	}
}
