using UnityEngine;

public class MeshCombineUtility
{
	public struct MeshInstance
	{
		public Mesh mesh;

		public int subMeshIndex;

		public Matrix4x4 transform;
	}

	public static Mesh Combine(MeshInstance[] combines, bool generateStrips)
	{
		// Legacy triangle strips expand to a different index count. Keep the
		// exact triangle list returned by Unity for each selected submesh.
		int vertexCount = 0;
		int indexCount = 0;
		var sourceTriangles = new int[combines.Length][];
		for (int i = 0; i < combines.Length; i++)
		{
			MeshInstance item = combines[i];
			if (!item.mesh)
				continue;
			vertexCount += item.mesh.vertexCount;
			sourceTriangles[i] = item.mesh.GetTriangles(item.subMeshIndex);
			indexCount += sourceTriangles[i].Length;
		}
		var positions = new Vector3[vertexCount];
		var normals = new Vector3[vertexCount];
		var tangents = new Vector4[vertexCount];
		var uv = new Vector2[vertexCount];
		var uv2 = new Vector2[vertexCount];
		var colors = new Color[vertexCount];
		var triangles = new int[indexCount];
		int vertexOffset = 0;
		int indexOffset = 0;
		for (int i = 0; i < combines.Length; i++)
		{
			MeshInstance item = combines[i];
			Mesh source = item.mesh;
			if (!source)
				continue;
			int count = source.vertexCount;
			int offset = vertexOffset;
			Copy(count, source.vertices, positions, ref offset, item.transform);
			Matrix4x4 normalMatrix = item.transform.inverse.transpose;
			offset = vertexOffset;
			CopyNormal(count, source.normals, normals, ref offset, normalMatrix);
			offset = vertexOffset;
			CopyTangents(count, source.tangents, tangents, ref offset, normalMatrix);
			offset = vertexOffset;
			Copy(count, source.uv, uv, ref offset);
			offset = vertexOffset;
			Copy(count, source.uv2, uv2, ref offset);
			offset = vertexOffset;
			CopyColors(count, source.colors, colors, ref offset);
			foreach (int index in sourceTriangles[i])
				triangles[indexOffset++] = index + vertexOffset;
			vertexOffset += count;
		}
		Mesh result = new Mesh();
		result.name = "Combined Mesh";
		if (vertexCount > 65535)
			result.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
		result.vertices = positions;
		result.normals = normals;
		result.colors = colors;
		result.uv = uv;
		result.uv2 = uv2;
		result.tangents = tangents;
		result.triangles = triangles;
		return result;
	}


	private static void Copy(int vertexcount, Vector3[] src, Vector3[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			ref Vector3 reference = ref dst[i + offset];
			reference = transform.MultiplyPoint(src[i]);
		}
		offset += vertexcount;
	}

	private static void CopyNormal(int vertexcount, Vector3[] src, Vector3[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			ref Vector3 reference = ref dst[i + offset];
			reference = transform.MultiplyVector(src[i]).normalized;
		}
		offset += vertexcount;
	}

	private static void Copy(int vertexcount, Vector2[] src, Vector2[] dst, ref int offset)
	{
		for (int i = 0; i < src.Length; i++)
		{
			ref Vector2 reference = ref dst[i + offset];
			reference = src[i];
		}
		offset += vertexcount;
	}

	private static void CopyColors(int vertexcount, Color[] src, Color[] dst, ref int offset)
	{
		for (int i = 0; i < src.Length; i++)
		{
			ref Color reference = ref dst[i + offset];
			reference = src[i];
		}
		offset += vertexcount;
	}

	private static void CopyTangents(int vertexcount, Vector4[] src, Vector4[] dst, ref int offset, Matrix4x4 transform)
	{
		for (int i = 0; i < src.Length; i++)
		{
			Vector4 vector = src[i];
			Vector3 v = new Vector3(vector.x, vector.y, vector.z);
			v = transform.MultiplyVector(v).normalized;
			ref Vector4 reference = ref dst[i + offset];
			reference = new Vector4(v.x, v.y, v.z, vector.w);
		}
		offset += vertexcount;
	}
}
