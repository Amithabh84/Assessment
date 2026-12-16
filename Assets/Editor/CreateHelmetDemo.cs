using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Linq;

public static class CreateHelmetDemo
{
    const string Demo = "Assets/Scenes/XR Helmet Demo.unity";
    const string Samples = "Assets/Samples/XR Interaction Toolkit/3.7.0/";

    [InitializeOnLoadMethod]
    static void QueueSetup()
    {
        if (!SessionState.GetBool("Trainer.XR.Setup2", false) && !System.IO.File.Exists(Demo))
            EditorApplication.delayCall += Build;
    }

    [MenuItem("Tools/Safety Trainer/Create XR Helmet Demo")]
    static void Build()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || System.IO.File.Exists(Demo)) return;
        var rig = AssetDatabase.LoadAssetAtPath<GameObject>(Samples + "Starter Assets/Prefabs/XR Origin (XR Rig).prefab");
        var sim = AssetDatabase.LoadAssetAtPath<GameObject>(Samples + "XR Device Simulator/XR Device Simulator.prefab");
        if (!rig || !sim) { Debug.LogWarning("Import XR samples and run Tools/Safety Trainer/Create XR Helmet Demo."); return; }
        SessionState.SetBool("Trainer.XR.Setup2", true);
        if (!AssetDatabase.CopyAsset("Assets/Scenes/machine scene.unity", Demo)) return;
        var scene = EditorSceneManager.OpenScene(Demo, OpenSceneMode.Additive);
        bool saved = false;
        try
        {
            var roots = scene.GetRootGameObjects();
            var input = roots.SelectMany(x => x.GetComponentsInChildren<TrainerInput>()).Single();
            var helmet = roots.SelectMany(x => x.GetComponentsInChildren<TrainerItem>())
                .Single(x => x.action == TrainerItem.Kind.wear_helmet);
            input.gameObject.SetActive(false);
            var player = (GameObject)PrefabUtility.InstantiatePrefab(rig, scene);
            var head = player.GetComponentInChildren<Camera>().transform;
            var locomotion = player.GetComponentsInChildren<Transform>(true).FirstOrDefault(t => t.name == "Locomotion");
            if (locomotion)
            {
                locomotion.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(locomotion.gameObject);
            }
            player.transform.position = helmet.GetComponent<Collider>().bounds.center + new Vector3(.10f, -.98f, -.65f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(player.transform);
            PrefabUtility.InstantiatePrefab(sim, scene);
            var manager = new GameObject("XR Interaction Manager");
            SceneManager.MoveGameObjectToScene(manager, scene);
            manager.AddComponent<XRInteractionManager>();
            var target = new GameObject("HelmetWearPoint XR").transform;
            SceneManager.MoveGameObjectToScene(target.gameObject, scene);
            target.SetParent(head, false);
            target.localPosition = Vector3.up * .25f;
            helmet.destination = target;
            if (PrefabUtility.IsPartOfPrefabInstance(helmet))
                PrefabUtility.RecordPrefabInstancePropertyModifications(helmet);
            if (!helmet.TryGetComponent<Rigidbody>(out var body)) body = helmet.gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
            var grab = helmet.gameObject.AddComponent<XRGrabInteractable>();
            grab.throwOnDetach = false;
            grab.useDynamicAttach = true;
            var equip = helmet.gameObject.AddComponent<XRHelmetEquip>();
            equip.trainer = input.trainer;
            equip.head = head;
            saved = EditorSceneManager.SaveScene(scene);
            if (saved) Debug.Log("XR helmet demo ready at " + Demo);
        }
        finally
        {
            EditorSceneManager.CloseScene(scene, true);
            if (!saved) AssetDatabase.DeleteAsset(Demo);
        }
    }
}
