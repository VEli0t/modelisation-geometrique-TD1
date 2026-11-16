using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

public class ex3Sphere : MonoBehaviour
{
    [SerializeField] private float rayon = 1f;
    [SerializeField] private int nbParalleles = 6;
    [SerializeField] private int nbMeridiens = 8;

    private Mesh mesh;

    void Start()
    {
        GenerateCylinder();
    }

    void GenerateCylinder()
    {
        mesh = new Mesh();

        // nbParalleles * nbMeridiens + 2 sommets
        Vector3[] vertices = new Vector3[nbParalleles * nbMeridiens + 2];

        for (int i = 0; i < nbParalleles; i++)
        {
            float phi = Mathf.PI * (i + 1) / (nbParalleles + 1);

            for (int j = 0; j < nbMeridiens; j++)
            {
                float theta = 2f * Mathf.PI * j / nbMeridiens;

                float x = rayon * math.sin(phi) * math.cos(theta);
                float y = rayon * math.cos(phi);
                float z = rayon * math.sin(phi) * math.sin(theta);

                vertices[i * nbMeridiens + j] = new Vector3(x, y, z);
            }
        }

        int index_nord = nbMeridiens * nbParalleles;
        int index_sud = index_nord + 1;

        vertices[index_nord] = new Vector3(0, rayon, 0);
        vertices[index_sud] = new Vector3(0, -rayon, 0);

        int[] triangles = new int[nbParalleles * nbMeridiens * 6];

        int index = 0;

        for (int i = 0; i < nbParalleles - 1; i++)
        {
            for (int j = 0; j < nbMeridiens; j++)
            {
                int next_j = (j + 1) % nbMeridiens;

                int a = i * nbMeridiens + j;
                int b = i * nbMeridiens + next_j;
                int c = (i + 1) * nbMeridiens + j;
                int d = (i + 1) * nbMeridiens + next_j;

                // Premier triangle
                triangles[index++] = a;
                triangles[index++] = b;
                triangles[index++] = c;

                // Deuxième triangle
                triangles[index++] = b;
                triangles[index++] = d;
                triangles[index++] = c;
            }
        }

        for (int j = 0; j < nbMeridiens; j++)
        {
            int next_j = (j + 1) % nbMeridiens;

            // pole Nord
            triangles[index++] = next_j;
            triangles[index++] = j;
            triangles[index++] = index_nord;

            // pole Sud
            int dernierAnneau = (nbParalleles - 1) * nbMeridiens;

            triangles[index++] = index_sud;
            triangles[index++] = dernierAnneau + next_j;
            triangles[index++] = dernierAnneau + j;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = mesh;
    }



    void Update()
    {
        if (mesh == null) return;

        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

        // trace les arrêtes
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 a = transform.TransformPoint(vertices[triangles[i]]);
            Vector3 b = transform.TransformPoint(vertices[triangles[i + 1]]);
            Vector3 c = transform.TransformPoint(vertices[triangles[i + 2]]);

            Debug.DrawLine(a, b, Color.red);
            Debug.DrawLine(b, c, Color.red);
            Debug.DrawLine(c, a, Color.red);
        }
    }
}
