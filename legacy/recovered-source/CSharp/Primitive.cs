using UnityEngine;

public class Primitive
{
	public static Mesh CreateQuad(float dim)
	{
		return CreateQuad(dim, "Quad");
	}

	public static Mesh CreateQuad(float dim, string name)
	{
		Mesh mesh = new Mesh();
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(dim, 0f - dim, 0.01f),
			new Vector3(0f - dim, 0f - dim, 0.01f),
			new Vector3(dim, dim, 0.01f),
			new Vector3(0f - dim, dim, 0.01f)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[6] { 1, 0, 3, 3, 0, 2 };
		mesh.name = name;
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		mesh.RecalculateNormals();
		return mesh;
	}

	public static Mesh CreateCube(float dim, string name)
	{
		Mesh mesh = new Mesh();
		Vector3[] vertices = new Vector3[24]
		{
			new Vector3(dim, 0f - dim, dim),
			new Vector3(0f - dim, 0f - dim, dim),
			new Vector3(dim, dim, dim),
			new Vector3(0f - dim, dim, dim),
			new Vector3(dim, dim, 0f - dim),
			new Vector3(0f - dim, dim, 0f - dim),
			new Vector3(dim, 0f - dim, 0f - dim),
			new Vector3(0f - dim, 0f - dim, 0f - dim),
			new Vector3(dim, dim, dim),
			new Vector3(0f - dim, dim, dim),
			new Vector3(dim, dim, 0f - dim),
			new Vector3(0f - dim, dim, 0f - dim),
			new Vector3(dim, 0f - dim, 0f - dim),
			new Vector3(0f - dim, 0f - dim, dim),
			new Vector3(0f - dim, 0f - dim, 0f - dim),
			new Vector3(dim, 0f - dim, dim),
			new Vector3(0f - dim, 0f - dim, dim),
			new Vector3(0f - dim, dim, 0f - dim),
			new Vector3(0f - dim, 0f - dim, 0f - dim),
			new Vector3(0f - dim, dim, dim),
			new Vector3(dim, 0f - dim, 0f - dim),
			new Vector3(dim, dim, dim),
			new Vector3(dim, 0f - dim, dim),
			new Vector3(dim, dim, 0f - dim)
		};
		Vector2[] uv = new Vector2[24]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f),
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 0f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(0f, 0f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(0f, 0f),
			new Vector2(1f, 1f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f)
		};
		int[] triangles = new int[36]
		{
			1, 0, 3, 3, 0, 2, 9, 8, 5, 5,
			8, 4, 11, 10, 7, 7, 10, 6, 14, 12,
			13, 13, 12, 15, 18, 16, 17, 17, 16, 19,
			22, 20, 21, 21, 20, 23
		};
		mesh.name = name;
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		mesh.RecalculateNormals();
		return mesh;
	}
}
