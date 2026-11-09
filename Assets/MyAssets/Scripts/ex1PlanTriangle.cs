using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]

public class ex1PlanTriangle : MonoBehaviour
{
    [SerializeField] private int nbLignes = 2;
    [SerializeField] private int nbColonnes = 3;

    private Mesh mesh;

    void Start()
    {
        mesh = new Mesh();

        Vector3[] vertices = new Vector3[
            (nbLignes + 1) * (nbColonnes + 1)
        ];

        int index = 0;

        for (int i = 0; i <= nbLignes; i++)
        {
            for (int j = 0; j <= nbColonnes; j++)
            {
                vertices[index] = new Vector3(j, 0, i);
                index++;
            }
        }

        int[] triangles = new int[
            nbLignes * nbColonnes * 6
        ];

        index = 0;

        for (int i = 0; i < nbLignes; i++)
        {
            for (int j = 0; j < nbColonnes; j++)
            {
                int a = i * (nbColonnes + 1) + j;
                int b = a + 1;
                int c = a + nbColonnes + 1; // + nbColonnes = passer a la prochaine ligne
                int d = c + 1;

                // Premier triangle
                triangles[index++] = a;
                triangles[index++] = c;
                triangles[index++] = b;

                // Deuxième triangle
                triangles[index++] = b;
                triangles[index++] = c;
                triangles[index++] = d;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }


    void Update()
    {
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;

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
