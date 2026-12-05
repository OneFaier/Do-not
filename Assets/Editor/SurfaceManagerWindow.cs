using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public class SurfaceManagerWindow : EditorWindow
{
    [SerializeField] private const string DefaultFolder = "Assets/GO/Surfaces";

    private Vector2 globalScroll;
    private Vector2 listScroll;
    private readonly List<SurfaceTypeSO> surfaces = new List<SurfaceTypeSO>();
    private SurfaceTypeSO selected;
    private Editor cachedEditor;
    private string newName = "Glace";

    [MenuItem("Tools/Climbing/Surface Manager")]
    public static void ShowWindow() => GetWindow<SurfaceManagerWindow>("Gestionnaire de Surfaces");

    private void OnEnable() => Refresh();

    private void OnDisable()
    {
        if (cachedEditor != null)
            DestroyImmediate(cachedEditor);
    }

    private void Refresh()
    {
        surfaces.Clear();
        foreach (string guid in AssetDatabase.FindAssets("t:SurfaceTypeSO"))
        {
            var surface = AssetDatabase.LoadAssetAtPath<SurfaceTypeSO>(AssetDatabase.GUIDToAssetPath(guid));
            if (surface != null)
                surfaces.Add(surface);
        }
    }

    private void OnGUI()
    {
        globalScroll = EditorGUILayout.BeginScrollView(globalScroll);

        GUILayout.Label("Gestionnaire des Types de Surfaces", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Crée, gère et supprime les surfaces rapidement.", MessageType.Info);

        if (GUILayout.Button("Rafraîchir"))
            Refresh();

        EditorGUILayout.Space(8);

        // Création rapide
        EditorGUILayout.BeginVertical("box");
        GUILayout.Label("Nouvelle surface", EditorStyles.boldLabel);
        EditorGUILayout.TextField(DefaultFolder);
        EditorGUILayout.BeginHorizontal();
        newName = EditorGUILayout.TextField("Nom", newName);
        if (GUILayout.Button("Créer", GUILayout.Width(90)) && !string.IsNullOrWhiteSpace(newName))
            CreateSurface();
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        EditorGUILayout.Space(8);

        EditorGUILayout.BeginHorizontal();

        // Colonne gauche : liste
        EditorGUILayout.BeginVertical("box", GUILayout.Width(240), GUILayout.MinHeight(200));
        GUILayout.Label($"Surfaces ({surfaces.Count})", EditorStyles.boldLabel);

        listScroll = EditorGUILayout.BeginScrollView(listScroll);
        foreach (var surface in surfaces)
        {
            GUI.backgroundColor = selected == surface ? Color.cyan : Color.white;
            string label = string.IsNullOrEmpty(surface.surfaceName) ? surface.name : surface.surfaceName;
            if (GUILayout.Button(label, GUILayout.Height(28)))
                SelectSurface(surface);
        }
        GUI.backgroundColor = Color.white;
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();

        // Colonne droite : inspector + aperçu
        EditorGUILayout.BeginVertical("box", GUILayout.ExpandHeight(true));
        GUILayout.Label("Propriétés", EditorStyles.boldLabel);

        if (selected != null)
        {
            if (cachedEditor == null)
                cachedEditor = Editor.CreateEditor(selected);

            cachedEditor.OnInspectorGUI();

            if (selected.surfaceMaterial != null)
            {
                EditorGUILayout.Space(8);
                GUILayout.Label("Aperçu du matériau", EditorStyles.boldLabel);

                Texture2D preview = AssetPreview.GetAssetPreview(selected.surfaceMaterial);
                if (preview != null)
                {
                    GUILayout.BeginHorizontal();
                    GUILayout.FlexibleSpace();
                    GUILayout.Label(preview, GUILayout.Width(110), GUILayout.Height(110));
                    GUILayout.FlexibleSpace();
                    GUILayout.EndHorizontal();
                }
                else
                {
                    Repaint();
                }
            }

            EditorGUILayout.Space(12);

            if (GUILayout.Button("Localiser dans Project"))
            {
                Selection.activeObject = selected;
                EditorGUIUtility.PingObject(selected);
            }

            GUI.backgroundColor = new Color(1f, 0.4f, 0.4f);
            if (GUILayout.Button("Supprimer", GUILayout.Height(28)) &&
                EditorUtility.DisplayDialog("Supprimer", $"Supprimer '{selected.surfaceName}' ?", "Oui", "Annuler"))
            {
                DeleteSelected();
            }
            GUI.backgroundColor = Color.white;
        }
        else
        {
            EditorGUILayout.HelpBox("Sélectionne une surface à gauche.", MessageType.Info);
        }

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndScrollView();
    }

    private void SelectSurface(SurfaceTypeSO surface)
    {
        if (selected == surface) return;
        selected = surface;
        if (cachedEditor != null)
            DestroyImmediate(cachedEditor);
        cachedEditor = Editor.CreateEditor(selected);
    }

    private void CreateSurface()
    {
        if (!AssetDatabase.IsValidFolder(DefaultFolder))
        {
            Directory.CreateDirectory(DefaultFolder);
            AssetDatabase.Refresh();
        }

        var asset = CreateInstance<SurfaceTypeSO>();
        asset.surfaceName = newName;
        string path = AssetDatabase.GenerateUniqueAssetPath($"{DefaultFolder}/Surface_{newName}.asset");

        AssetDatabase.CreateAsset(asset, path);
        AssetDatabase.SaveAssets();
        Refresh();
        SelectSurface(asset);
    }

    private void DeleteSelected()
    {
        string path = AssetDatabase.GetAssetPath(selected);
        if (!string.IsNullOrEmpty(path))
            AssetDatabase.DeleteAsset(path);

        if (cachedEditor != null)
            DestroyImmediate(cachedEditor);
        cachedEditor = null;
        selected = null;
        Refresh();
    }
}