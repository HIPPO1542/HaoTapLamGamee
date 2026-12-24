using System;
using System.IO;
using MaPhap.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace MaPhap.Editor
{
    public static class AtlasScenes
    {
        private static string Folder(int zone) => $"Assets/_Project/Scenes/Cum{WorldAtlas.Cluster(zone)}";

        public static string PathFor(int zone)
        {
            string title = WorldAtlas.Name(zone).Replace("Đ","D").Replace("đ","d");
            var slug = new System.Text.StringBuilder();
            foreach (char c in title.Normalize(System.Text.NormalizationForm.FormD))
                if (c < 128 && char.IsLetterOrDigit(c)) slug.Append(c);
            return $"{Folder(zone)}/Map_{zone:00}_{slug}.unity";
        }

        // Tạo một lần. Các lần dựng lại địa hình chỉ cập nhật prefab nguồn.
        [MenuItem("MaPhap/Tạo Scene còn thiếu cho Cụm 2–5")]
        public static void CreateMissing()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var active = SceneManager.GetActiveScene();
            if (Application.isBatchMode && string.IsNullOrEmpty(active.path))
                active = EditorSceneManager.OpenScene("Assets/_Project/Scenes/Map_KhoiDau.unity", OpenSceneMode.Single);
            if (string.IsNullOrEmpty(active.path))
            {
                Debug.LogWarning("Hãy lưu Scene đang mở trước khi tạo các Scene bản đồ.");
                return;
            }
            try
            {
                for (int zone=WorldAtlas.First; zone<=WorldAtlas.Last; zone++)
                {
                    string path = PathFor(zone);
                    if (File.Exists(path)) continue;
                    var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/Resources/Atlas/{zone}.prefab");
                    if (!prefab) throw new FileNotFoundException(WorldAtlas.Name(zone));
                    if (!AssetDatabase.IsValidFolder(Folder(zone)))
                        AssetDatabase.CreateFolder("Assets/_Project/Scenes", $"Cum{WorldAtlas.Cluster(zone)}");

                    var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                    try
                    {
                        SceneManager.SetActiveScene(scene);
                        var root = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                        float center = (WorldAtlas.Right(zone)-10f)*.5f;
                        // Trong Scene view, trải nền ra hết chiều ngang để xem cả hai mép.
                        foreach (Transform plane in root.transform.Find("AtlasLayers"))
                        {
                            plane.localPosition = new Vector3(center, 6, 0);
                            plane.localScale = new Vector3(Mathf.Max(2.3f,(WorldAtlas.Right(zone)+14)/27f),2.3f,1);
                            PrefabUtility.RecordPrefabInstancePropertyModifications(plane);
                        }
                        var camera = new GameObject("Main Camera").AddComponent<Camera>();
                        camera.tag = "MainCamera";
                        camera.orthographic = true;
                        camera.orthographicSize = 6;
                        camera.clearFlags = CameraClearFlags.SolidColor;
                        camera.transform.position = new Vector3(center,zone is 10 or 16 ? 6 : 4,-10);
                        var light = new GameObject("Global Light 2D").AddComponent<Light2D>();
                        light.lightType = Light2D.LightType.Global;
                        light.intensity = 1;
                        if (!EditorSceneManager.SaveScene(scene,path)) throw new IOException(path);
                    }
                    finally { EditorSceneManager.CloseScene(scene,true); }
                }
            }
            finally
            {
                if (active.IsValid() && active.isLoaded) SceneManager.SetActiveScene(active);
            }
        }
    }
}
