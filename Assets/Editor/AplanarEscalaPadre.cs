using UnityEditor;
using UnityEngine;

public static class AplanarEscalaPadre
{
    [MenuItem("Tools/Aplanar escala del padre (mantener posiciones)")]
    static void Aplanar()
    {
        foreach (var padre in Selection.transforms)
        {
            int n = padre.childCount;
            var posiciones = new Vector3[n];

            // Apuntar dónde está cada hijo ahora mismo, en el mundo
            for (int i = 0; i < n; i++)
            {
                var hijo = padre.GetChild(i);
                posiciones[i] = hijo.position;
                Undo.RecordObject(hijo, "Aplanar escala del padre");
            }

            Undo.RecordObject(padre, "Aplanar escala del padre");
            padre.localScale = Vector3.one;

            // Devolver cada hijo a su sitio
            for (int i = 0; i < n; i++)
                padre.GetChild(i).position = posiciones[i];
        }
    }
}