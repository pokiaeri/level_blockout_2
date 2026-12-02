#if UNITY_EDITOR
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

[InitializeOnLoad]
internal static class ClickySceneInspect
{
    private const string Output = "/Users/poki/Library/Application Support/Clicky/projects/jobs/making-cakerabbit-collectible-e4e973fce2/tmp/scene-inspect.txt";
    static ClickySceneInspect() { EditorApplication.delayCall += Inspect; }
    private static void Inspect()
    {
        try
        {
            var b = new StringBuilder();
            for (int s = 0; s < SceneManager.sceneCount; s++)
            {
                var scene = SceneManager.GetSceneAt(s);
                b.AppendLine($"Scene: {scene.path}, loaded={scene.isLoaded}, dirty={scene.isDirty}");
                if (!scene.isLoaded) continue;
                foreach (var root in scene.GetRootGameObjects())
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    var go = t.gameObject;
                    if (go.name.IndexOf("CakeRabbit", StringComparison.OrdinalIgnoreCase) < 0 &&
                        go.GetComponent<CharacterController>() == null &&
                        go.GetComponent("ThirdPersonController") == null &&
                        go.GetComponent("FirstPersonController") == null) continue;
                    string path = go.name; for (var p = t.parent; p != null; p = p.parent) path = p.name + "/" + path;
                    b.AppendLine($"Object: {path}; active={go.activeInHierarchy}; tag={go.tag}; pos={t.position}; scale={t.lossyScale}");
                    foreach (var c in go.GetComponents<Component>()) b.AppendLine("  component: " + (c == null ? "MISSING" : c.GetType().FullName));
                    foreach (var r in go.GetComponentsInChildren<Renderer>(true)) b.AppendLine($"  renderer: {r.name}, bounds={r.bounds}, enabled={r.enabled}");
                    foreach (var c in go.GetComponentsInChildren<Collider>(true)) b.AppendLine($"  collider: {c.name}, {c.GetType().Name}, bounds={c.bounds}, trigger={c.isTrigger}");
                }
            }
            File.WriteAllText(Output, b.ToString());
        }
        catch (Exception e) { File.WriteAllText(Output, e.ToString()); }
    }
}
#endif
