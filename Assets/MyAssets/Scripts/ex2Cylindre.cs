using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]

public class ex2Cylindre : MonoBehaviour
{
    [SerializeField] private float rayon = 1f;
    [SerializeField] private float hauteur = 2f;
    [SerializeField] private int nbMeridiens = 8;

    private Mesh mesh;

    void Start()
    {
        GenerateCylinder();
    }

    void GenerateCylinder()
    {
        mesh = new Mesh();

        // 2 sommets par méridien + 2 centres
        Vector3[] vertices = new Vector3[nbMeridiens * 2 + 2];

        for (int i = 0; i < nbMeridiens; i++)
        {
            float angle = 2f * Mathf.PI * i / nbMeridiens;

            float x = rayon * Mathf.Cos(angle);
            float z = rayon * Mathf.Sin(angle);

            vertices[i * 2] = new Vector3(x, 0, z); // -hauteur / 2f
            vertices[i * 2 + 1] = new Vector3(x, hauteur, z); // hauteur / 2f
        }

        int centreBas = nbMeridiens * 2;
        int centrehaut = nbMeridiens * 2 + 1;

        vertices[centreBas] = new Vector3(0, 0, 0);
        vertices[centrehaut] = new Vector3(0, hauteur, 0);

        int[] triangles = new int[nbMeridiens * 12];

        int index = 0;

        for (int i = 0; i < nbMeridiens; i++)
        {
            int next = (i + 1) % nbMeridiens;

            int bas = i * 2;
            int haut = bas + 1;

            int basSuivant = next * 2;
            int hautSuivant = basSuivant + 1;

            // 1er triangle
            triangles[index++] = bas;
            triangles[index++] = haut;
            triangles[index++] = basSuivant;

            // 2eme triangle
            triangles[index++] = basSuivant;
            triangles[index++] = haut;
            triangles[index++] = hautSuivant;

            // 3eme triangle (face inf)
            triangles[index++] = bas;
            triangles[index++] = centreBas;
            triangles[index++] = basSuivant;

            // 4eme triangle (face sup)
            triangles[index++] = haut;
            triangles[index++] = centrehaut;
            triangles[index++] = hautSuivant;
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
