using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace InterviewTasks.Content.AtlasReport
{
    public static class AtlasReportTool
    {
        [MenuItem("Tools/Atlas Report")]
        public static void Run()
        {
            string[] guids = AssetDatabase.FindAssets("t:SpriteAtlas");
            var rows = new List<string>();
            var textures = new List<Texture2D>();

            for (int i = 0; i < guids.Length; i++)
            {
                string atlasPath = AssetDatabase.GUIDToAssetPath(guids[i]);
                EditorUtility.DisplayProgressBar("Atlas Report", atlasPath, (float)i / guids.Length);

                SpriteAtlas atlas = AssetDatabase.LoadAssetAtPath<SpriteAtlas>(atlasPath);
                Object[] packables = atlas.GetPackables();
                long totalBytes = 0;

                foreach (Object packable in packables)
                {
                    Texture2D texture = packable as Texture2D;

                    if (texture == null)
                    {
                        continue;
                    }

                    textures.Add(texture);

                    if (texture.isReadable == false)
                    {
                        string texturePath = AssetDatabase.GetAssetPath(texture);
                        var importer = (TextureImporter)AssetImporter.GetAtPath(texturePath);
                        importer.isReadable = true;
                        importer.SaveAndReimport();
                    }

                    byte[] raw = texture.GetRawTextureData();
                    totalBytes += raw.Length;
                }

                rows.Add($"{atlasPath};{packables.Length};{totalBytes}");
            }

            File.WriteAllLines("atlas-report.csv", rows);
            Debug.Log($"Atlases: {guids.Length}, textures: {textures.Count}");
        }
    }
}
