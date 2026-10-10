#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public static class EcoBotWebGLMaterialFix
{
    private const string SourceFolder = "Assets/Toon Gas Station";
    private const string BackupFolder = "Assets/_EcoBotMaterialBackup";
    private const string CompatibleShaderName = "Universal Render Pipeline/Simple Lit";

    [MenuItem("Tools/EcoBot WebGL/Convertir materiales para WebGL")]
    private static void ConvertMaterials()
    {
        Shader compatibleShader = Shader.Find(CompatibleShaderName);
        if (compatibleShader == null)
        {
            EditorUtility.DisplayDialog(
                "No se encontró el shader URP",
                "Unity no encontró Universal Render Pipeline/Simple Lit. Verifica que el proyecto tenga URP instalado y activo.",
                "Aceptar");
            return;
        }

        if (!AssetDatabase.IsValidFolder(BackupFolder))
            AssetDatabase.CreateFolder("Assets", "_EcoBotMaterialBackup");

        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { SourceFolder });
        int converted = 0;
        int failed = 0;

        foreach (string guid in materialGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            if (material == null || !IsTargetShader(material.shader))
                continue;

            string backupPath = BackupFolder + "/" + Path.GetFileNameWithoutExtension(assetPath) + ".mat";
            if (!File.Exists(backupPath) && !AssetDatabase.CopyAsset(assetPath, backupPath))
            {
                Debug.LogError("No se pudo crear una copia de seguridad para " + assetPath);
                failed++;
                continue;
            }

            Texture baseTexture = GetTexture(material, "_TextureSample", "_BaseMap", "_MainTex");
            Vector2 textureScale = Vector2.one;
            Vector2 textureOffset = Vector2.zero;
            string sourceTextureProperty = GetTextureProperty(material, "_TextureSample", "_BaseMap", "_MainTex");
            if (baseTexture != null && !string.IsNullOrEmpty(sourceTextureProperty))
            {
                textureScale = material.GetTextureScale(sourceTextureProperty);
                textureOffset = material.GetTextureOffset(sourceTextureProperty);
            }

            Color baseColor = Color.white;
            if (material.HasProperty("_BaseColor"))
                baseColor = material.GetColor("_BaseColor");
            else if (material.HasProperty("_Color"))
                baseColor = material.GetColor("_Color");

            Undo.RecordObject(material, "Convertir material para WebGL");
            material.shader = compatibleShader;
            if (material.HasProperty("_BaseMap") && baseTexture != null)
            {
                material.SetTexture("_BaseMap", baseTexture);
                material.SetTextureScale("_BaseMap", textureScale);
                material.SetTextureOffset("_BaseMap", textureOffset);
            }
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", baseColor);
            if (material.HasProperty("_Smoothness"))
                material.SetFloat("_Smoothness", 0.15f);

            EditorUtility.SetDirty(material);
            converted++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog(
            "Conversión terminada",
            "Materiales convertidos: " + converted + "\nErrores al guardar copias: " + failed +
            "\n\nLas copias originales están en Assets/_EcoBotMaterialBackup.",
            "Aceptar");
    }

    [MenuItem("Tools/EcoBot WebGL/Restaurar materiales originales")]
    private static void RestoreMaterials()
    {
        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { SourceFolder });
        int restored = 0;
        foreach (string guid in materialGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            string backupPath = BackupFolder + "/" + Path.GetFileNameWithoutExtension(assetPath) + ".mat";
            Material target = AssetDatabase.LoadAssetAtPath<Material>(assetPath);
            Material backup = AssetDatabase.LoadAssetAtPath<Material>(backupPath);
            if (target == null || backup == null)
                continue;

            Undo.RecordObject(target, "Restaurar material original");
            EditorUtility.CopySerialized(backup, target);
            EditorUtility.SetDirty(target);
            restored++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog(
            "Restauración terminada",
            "Materiales restaurados desde la copia: " + restored,
            "Aceptar");
    }

    private static bool IsTargetShader(Shader shader)
    {
        return shader != null &&
            (shader.name == "Toon/TGS_CustomToon" || shader.name == "Toon/TGS_CustomToonOutline");
    }

    private static string GetTextureProperty(Material material, params string[] properties)
    {
        foreach (string property in properties)
            if (material.HasProperty(property) && material.GetTexture(property) != null)
                return property;
        return null;
    }

    private static Texture GetTexture(Material material, params string[] properties)
    {
        string property = GetTextureProperty(material, properties);
        return string.IsNullOrEmpty(property) ? null : material.GetTexture(property);
    }
}
#endif
