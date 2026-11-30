using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]

public class ex4Cone : MonoBehaviour
{
    [SerializeField] private float rayon = 1f;
    [SerializeField] private float hauteur = 2f;
    [SerializeField] private float hauteurTroncature = 1.2f;
    [SerializeField] private int nbMeridiens = 16;

    private Mesh mesh;

    void Start()
    {
        GenerateCone();
    }

    void GenerateCone()
    {
        mesh = new Mesh();

        // on ajuste hauteurTroncature pour les cas d'erreur
        hauteurTroncature = Mathf.Clamp(hauteurTroncature, 0.01f, hauteur);

        float rayonHaut = rayon * (1f - (hauteurTroncature / hauteur));

        // 2 sommets par méridien + 2 centres
        Vector3[] vertices = new Vector3[nbMeridiens * 2 + 2];

        for (int i = 0; i < nbMeridiens; i++)
        {
            float angle = 2f * Mathf.PI * i / nbMeridiens;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            // Cercle inférieur
            vertices[i * 2] = new Vector3(rayon * cos, 0f, rayon * sin);

            // Cercle supérieur
            vertices[i * 2 + 1] = new Vector3(rayonHaut * cos, hauteurTroncature, rayonHaut * sin);
        }

        int centreBas = nbMeridiens * 2;
        int centreHaut = nbMeridiens * 2 + 1;

        vertices[centreBas] = new Vector3(0f, 0f, 0f);
        vertices[centreHaut] = new Vector3(0f, hauteurTroncature, 0f);

        // 4 triangles par méridien (4*3points donc)
        int[] triangles = new int[nbMeridiens * 12];
        int index = 0;

        for (int i = 0; i < nbMeridiens; i++)
        {
            int next = (i + 1) % nbMeridiens;

            int bas = i * 2;
            int haut = bas + 1;

            int basSuivant = next * 2;
            int hautSuivant = basSuivant + 1;

            // 1. Flanc extérieur
            triangles[index++] = bas;
            triangles[index++] = haut;
            triangles[index++] = basSuivant;

            // 2. Flanc extérieur
            triangles[index++] = basSuivant;
            triangles[index++] = haut;
            triangles[index++] = hautSuivant;

            // 3. Disque inférieur
            triangles[index++] = bas;
            triangles[index++] = basSuivant;
            triangles[index++] = centreBas;

            // 4. Disque supérieur
            triangles[index++] = haut;
            triangles[index++] = centreHaut;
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

        // Trace les arêtes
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
