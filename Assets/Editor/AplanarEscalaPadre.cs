using UnityEngine;
using UnityEditor;
using System;
using System.Collections.Generic;

public static class ResetScaleKeepPosition
{
    // Prefijo de los objetos que NO se reescalan a 1
    private const string EXCLUDE_PREFIX = "suelo_";

    // true  -> los "Suelo_*" conservan su TAMAÑO VISUAL en el mundo
    //          (su escala local se recalcula según el nuevo padre).
    // false -> los "Suelo_*" conservan su escala local tal cual.
    private const bool PRESERVE_WORLD_SCALE_FOR_EXCLUDED = true;

    private static bool IsExcluded(Transform t)
    {
        return t.name.StartsWith(EXCLUDE_PREFIX, StringComparison.OrdinalIgnoreCase);
    }

    [MenuItem("Tools/Reset Scale Keep World Position")]
    private static void Run()
    {
        GameObject root = Selection.activeGameObject;
        if (root == null)
        {
            Debug.LogWarning("Selecciona primero el objeto raíz (Planta_baja).");
            return;
        }

        // Orden devuelto: padre -> hijos -> nietos (el que necesitamos)
        Transform[] all = root.GetComponentsInChildren<Transform>(true);

        // 1) Guardar estado en el MUNDO
        var worldPos = new Dictionary<Transform, Vector3>();
        var worldRot = new Dictionary<Transform, Quaternion>();
        var worldScale = new Dictionary<Transform, Vector3>();
        foreach (Transform t in all)
        {
            worldPos[t] = t.position;
            worldRot[t] = t.rotation;
            worldScale[t] = t.lossyScale;
        }

        Undo.RecordObjects(all, "Reset Scale Keep World Position");

        int reseteados = 0, excluidos = 0;

        // 2) Escalas, de padre a hijo
        foreach (Transform t in all)
        {
            if (IsExcluded(t))
            {
                excluidos++;

                // Solo se compensa el "suelo" cuyo padre NO es otro suelo.
                // Los nietos (Suelo_10x12...) conservan su escala local,
                // así que heredan bien el tamaño de su padre.
                bool padreExcluido = t.parent != null && IsExcluded(t.parent);
                if (PRESERVE_WORLD_SCALE_FOR_EXCLUDED && !padreExcluido && t != root.transform)
                {
                    Vector3 p = t.parent != null ? t.parent.lossyScale : Vector3.one;
                    Vector3 w = worldScale[t];
                    t.localScale = new Vector3(
                        p.x != 0 ? w.x / p.x : w.x,
                        p.y != 0 ? w.y / p.y : w.y,
                        p.z != 0 ? w.z / p.z : w.z);
                }
                // Si no, no se toca su localScale.
            }
            else
            {
                t.localScale = Vector3.one;
                reseteados++;
            }
        }

        // 3) Recolocar en la posición/rotación de mundo originales
        foreach (Transform t in all)
        {
            t.position = worldPos[t];
            t.rotation = worldRot[t];
            EditorUtility.SetDirty(t);
        }

        Debug.Log($"Listo: {reseteados} objetos a escala 1, {excluidos} 'Suelo_*' excluidos. Posición de mundo conservada.");
    }
}