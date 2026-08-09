using System.Collections.Generic;
using ContainmentProtocol.Core;
using ContainmentProtocol.Interaction;
using ContainmentProtocol.Player;
using ContainmentProtocol.Repair;
using ContainmentProtocol.UI;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace ContainmentProtocol.Editor
{

public static class PhaseOneSceneBuilder
{
    private const string ProjectRoot = "Assets/_Project";
    private const string SceneFolder = ProjectRoot + "/Scenes";
    private const string ScenePath = SceneFolder + "/PhaseOneLab.unity";
    private const string DataFolder = ProjectRoot + "/Data";
    private const string ConfigPath = DataFolder + "/PhaseOneMatchConfig.asset";
    private const string MaterialFolder = ProjectRoot + "/Art/Materials";
    private const string VolumeProfilePath = DataFolder + "/ContainmentVolume.asset";
    private const string CharacterFolder = "Assets/ThirdParty/QuaterniusUniversalBaseCharacters";
    private const string MaleCharacterPath = CharacterFolder + "/Models/Superhero_Male_FullBody.fbx";
    private const string FemaleCharacterPath = CharacterFolder + "/Models/Superhero_Female_FullBody.fbx";
    private const string CharacterTextureFolder = CharacterFolder + "/Textures";
    private const string LabModelFolder = "Assets/ThirdParty/MilkAndBananaLabAssets/Models";
    private const string AnimationLibraryPath = "Assets/ThirdParty/QuaterniusUniversalAnimationLibrary/UAL1_Standard.fbx";
    private const string AnimatorControllerPath = ProjectRoot + "/Art/ScientistLocomotion.controller";

    [InitializeOnLoadMethod]
    private static void ScheduleInitialBuild()
    {
        EditorApplication.delayCall += EnsureSceneExists;
    }

    [MenuItem("Tools/Containment Protocol/Rebuild Phase 1 Scene")]
    public static void BuildScene()
    {
        EnsureFolder(SceneFolder);
        EnsureFolder(DataFolder);
        EnsureFolder(MaterialFolder);

        MatchConfigSO config = LoadOrCreateConfig();
        Material floorMaterial = LoadOrCreateMaterial("Floor", new Color(0.075f, 0.09f, 0.12f), Color.black);
        Material wallMaterial = LoadOrCreateMaterial("Wall", new Color(0.16f, 0.19f, 0.23f), Color.black);
        Material trimMaterial = LoadOrCreateMaterial("Trim", new Color(0.05f, 0.28f, 0.34f), new Color(0.02f, 0.2f, 0.3f));
        Material dangerMaterial = LoadOrCreateMaterial("Danger", new Color(0.42f, 0.05f, 0.06f), new Color(0.65f, 0.02f, 0.02f));
        Material stationMaterial = LoadOrCreateMaterial("Station", new Color(0.1f, 0.48f, 0.62f), new Color(0.02f, 0.35f, 0.55f));
        Material playerMaterial = LoadOrCreateMaterial("Player", new Color(0.78f, 0.84f, 0.88f), Color.black);
        Material hairMaterial = LoadOrCreateTexturedMaterial("Scientist Hair", CharacterTextureFolder + "/T_Hair_1_BaseColor.png", new Color(0.22f, 0.12f, 0.07f));
        Material eyeMaterial = LoadOrCreateTexturedMaterial("Scientist Eyes", CharacterTextureFolder + "/T_Eye_Brown.png", Color.white);
        Material maleMaterial = LoadOrCreateScientistMaterial("Scientist Male", CharacterTextureFolder + "/T_Superhero_Male_Ligh.png", new Color(0.78f, 0.88f, 0.92f), new Color(0.025f, 0.04f, 0.065f));
        Material femaleMaterial = LoadOrCreateScientistMaterial("Scientist Female", CharacterTextureFolder + "/T_Superhero_Female_Light_BaseColor.png", new Color(0.88f, 0.91f, 0.94f), new Color(0.035f, 0.05f, 0.075f));
        Material propMaterial = LoadOrCreateMaterial("Laboratory Equipment", new Color(0.38f, 0.48f, 0.55f), new Color(0.01f, 0.04f, 0.06f));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        ConfigureEnvironment();
        new GameObject("VISUAL_UPGRADE_V3_HUMANOID_PRESENTATION");
        Transform environment = new GameObject("ENVIRONMENT").transform;
        BuildLaboratory(environment, floorMaterial, wallMaterial, trimMaterial);
        BuildLaboratoryDressings(environment, propMaterial, stationMaterial);

        GameObject systemsObject = new("GAMEPLAY_SYSTEMS");
        GameStateController gameState = systemsObject.AddComponent<GameStateController>();
        RepairSystem repairSystem = systemsObject.AddComponent<RepairSystem>();
        SterilizationTimer timer = systemsObject.AddComponent<SterilizationTimer>();
        LockdownPresenter lockdown = systemsObject.AddComponent<LockdownPresenter>();
        GameBootstrap bootstrap = systemsObject.AddComponent<GameBootstrap>();

        CreateRepairStation("Electrical Power", new Vector3(-13f, 1f, 0f), repairSystem, stationMaterial, environment);
        CreateRepairStation("Cooling System", new Vector3(13f, 1f, 0f), repairSystem, stationMaterial, environment);
        CreateRepairStation("Main Computer", new Vector3(13f, 1f, 12f), repairSystem, stationMaterial, environment);

        RuntimeAnimatorController scientistAnimator = LoadOrCreateScientistAnimator();
        PlayerController player = CreatePlayer(playerMaterial, maleMaterial, eyeMaterial, hairMaterial, scientistAnimator, out InteractionSystem interaction);
        CreateScientistNpc("DR_MAYA_CHEN", "DR. MAYA CHEN\nRESEARCHER", FemaleCharacterPath, new Vector3(-2.8f, 0f, 11.7f), Quaternion.Euler(0f, 35f, 0f), femaleMaterial, eyeMaterial, hairMaterial, scientistAnimator, environment);
        CreateScientistNpc("DR_ELIAS_VOSS", "DR. ELIAS VOSS\nRESEARCHER", MaleCharacterPath, new Vector3(2.8f, 0f, 12.5f), Quaternion.Euler(0f, -140f, 0f), maleMaterial, eyeMaterial, hairMaterial, scientistAnimator, environment);
        FollowCamera followCamera = CreateCamera(player.transform);
        HudController hud = CreateHud(out Text repairText, out Text timerText, out Text promptText, out Text stateText, out Image interactionFill);
        hud.Configure(repairText, timerText, promptText, stateText, interactionFill);

        CreateLighting(environment, out Light[] normalLights, out Light[] emergencyLights);
        CreatePostProcessing();
        GameObject[] doors = CreateSecurityDoors(environment, dangerMaterial);
        lockdown.Configure(gameState, doors, normalLights, emergencyLights);

        bootstrap.Configure(config, gameState, repairSystem, timer, lockdown, hud, player, interaction, followCamera);

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        Selection.activeGameObject = systemsObject;
        AssetDatabase.SaveAssets();
        Debug.Log($"Phase 1 laboratory created at {ScenePath}");
    }

    private static void EnsureSceneExists()
    {
        EditorApplication.delayCall -= EnsureSceneExists;
        if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath))
        {
            BuildScene();
        }
    }

    private static void ConfigureEnvironment()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.075f, 0.09f, 0.13f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.025f, 0.035f, 0.055f);
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 15f;
        RenderSettings.fogEndDistance = 42f;
    }

    private static void BuildLaboratory(Transform parent, Material floor, Material wall, Material trim)
    {
        CreateRoom("Central Laboratory", Vector3.zero, new Vector2(12f, 10f), parent, floor, wall, trim);
        CreateRoom("Electrical Room", new Vector3(-13f, 0f, 0f), new Vector2(8f, 8f), parent, floor, wall, trim);
        CreateRoom("Cooling Room", new Vector3(13f, 0f, 0f), new Vector2(8f, 8f), parent, floor, wall, trim);
        CreateRoom("Medical Storage", new Vector3(0f, 0f, 12f), new Vector2(9f, 7f), parent, floor, wall, trim);
        CreateRoom("Security Room", new Vector3(-13f, 0f, 12f), new Vector2(8f, 7f), parent, floor, wall, trim);
        CreateRoom("Computer Control", new Vector3(13f, 0f, 12f), new Vector2(8f, 7f), parent, floor, wall, trim);

        CreateBox("West Corridor", new Vector3(-7.5f, -0.2f, 0f), new Vector3(3f, 0.4f, 3f), floor, parent);
        CreateBox("East Corridor", new Vector3(7.5f, -0.2f, 0f), new Vector3(3f, 0.4f, 3f), floor, parent);
        CreateBox("North Corridor", new Vector3(0f, -0.2f, 7f), new Vector3(3f, 0.4f, 4f), floor, parent);
        CreateBox("Security Corridor", new Vector3(-7.5f, -0.2f, 12f), new Vector3(3f, 0.4f, 2.5f), floor, parent);
        CreateBox("Control Corridor", new Vector3(7.5f, -0.2f, 12f), new Vector3(3f, 0.4f, 2.5f), floor, parent);

        CreateBox("Central Experiment Table", new Vector3(0f, 0.65f, 1f), new Vector3(4.2f, 1.3f, 1.4f), trim, parent);
        CreateBox("Medical Cabinet A", new Vector3(-2.7f, 1f, 13.7f), new Vector3(1.2f, 2f, 0.7f), wall, parent);
        CreateBox("Medical Cabinet B", new Vector3(2.7f, 1f, 13.7f), new Vector3(1.2f, 2f, 0.7f), wall, parent);
        CreateBox("Security Locker", new Vector3(-13f, 1f, 14f), new Vector3(2.5f, 2f, 0.8f), trim, parent);
    }

    private static void BuildLaboratoryDressings(Transform parent, Material propMaterial, Material accentMaterial)
    {
        CreateImportedProp("Central Lab Counter West", LabModelFolder + "/counter_counter.fbx", new Vector3(-3.4f, 0f, 1.7f), 1f, 90f, propMaterial, parent);
        CreateImportedProp("Central Lab Counter East", LabModelFolder + "/counter_counter_sink.fbx", new Vector3(3.4f, 0f, 1.7f), 1f, -90f, propMaterial, parent);
        CreateImportedProp("Research Microscope", LabModelFolder + "/machine_microscope.fbx", new Vector3(-3.1f, 1f, 1.5f), 0.48f, 25f, accentMaterial, parent);
        CreateImportedProp("Centrifuge", LabModelFolder + "/machine_centrifuge.fbx", new Vector3(3.15f, 1f, 1.55f), 0.42f, -20f, accentMaterial, parent);
        CreateImportedProp("Electronic Scale", LabModelFolder + "/machine_electronic_scale.fbx", new Vector3(-0.65f, 1.3f, 1f), 0.3f, 0f, propMaterial, parent);
        CreateImportedProp("Hot Plate", LabModelFolder + "/machine_hot_plate.fbx", new Vector3(0.65f, 1.3f, 1f), 0.25f, 0f, propMaterial, parent);
        CreateImportedProp("Beaker", LabModelFolder + "/bottle_glassware_beaker_large.fbx", new Vector3(-0.2f, 1.3f, 0.8f), 0.28f, 0f, accentMaterial, parent);
        CreateImportedProp("Erlenmeyer Flask", LabModelFolder + "/bottle_glassware_erlenmeyer_flask_medium.fbx", new Vector3(0.25f, 1.3f, 0.85f), 0.26f, 0f, accentMaterial, parent);
        CreateImportedProp("Test Tube Rack", LabModelFolder + "/bottle_test_tube_rack.fbx", new Vector3(0f, 1.3f, 1.25f), 0.22f, 15f, accentMaterial, parent);
        CreateImportedProp("Safety Glasses", LabModelFolder + "/ppe_safety_glasses.fbx", new Vector3(2.25f, 1.2f, 13.5f), 0.18f, 15f, accentMaterial, parent);
        CreateImportedProp("Rubber Gloves", LabModelFolder + "/ppe_rubber_gloves.fbx", new Vector3(2.7f, 1.2f, 13.5f), 0.2f, -15f, accentMaterial, parent);

        CreateBox("Observation Window", new Vector3(0f, 1.35f, 4.72f), new Vector3(4.5f, 1.25f, 0.08f), accentMaterial, parent);
        CreateBox("Diagnostic Screen A", new Vector3(-1.6f, 1.8f, 4.62f), new Vector3(1.15f, 0.62f, 0.06f), accentMaterial, parent);
        CreateBox("Diagnostic Screen B", new Vector3(1.6f, 1.8f, 4.62f), new Vector3(1.15f, 0.62f, 0.06f), accentMaterial, parent);
    }

    private static GameObject CreateImportedProp(string name, string assetPath, Vector3 position, float targetHeight, float yaw, Material material, Transform parent)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
        if (prefab == null)
        {
            return CreateBox(name + " (Fallback)", position + Vector3.up * targetHeight * 0.5f, new Vector3(targetHeight, targetHeight, targetHeight), material, parent);
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = name;
        instance.transform.SetParent(parent);
        instance.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
        FitImportedModel(instance, targetHeight);
        SetRendererMaterial(instance, material);
        return instance;
    }

    private static void CreateRoom(string roomName, Vector3 center, Vector2 size, Transform parent, Material floor, Material wall, Material trim)
    {
        Transform room = new GameObject(roomName).transform;
        room.SetParent(parent);
        CreateBox("Floor", center + Vector3.down * 0.2f, new Vector3(size.x, 0.4f, size.y), floor, room);

        const float wallHeight = 2.2f;
        const float wallThickness = 0.35f;
        float halfX = size.x * 0.5f;
        float halfZ = size.y * 0.5f;
        float segmentX = Mathf.Max(1.4f, size.x * 0.3f);
        float segmentZ = Mathf.Max(1.4f, size.y * 0.3f);

        CreateBox("North Wall L", center + new Vector3(-halfX + segmentX * 0.5f, wallHeight * 0.5f, halfZ), new Vector3(segmentX, wallHeight, wallThickness), wall, room);
        CreateBox("North Wall R", center + new Vector3(halfX - segmentX * 0.5f, wallHeight * 0.5f, halfZ), new Vector3(segmentX, wallHeight, wallThickness), wall, room);
        CreateBox("South Wall L", center + new Vector3(-halfX + segmentX * 0.5f, wallHeight * 0.5f, -halfZ), new Vector3(segmentX, wallHeight, wallThickness), wall, room);
        CreateBox("South Wall R", center + new Vector3(halfX - segmentX * 0.5f, wallHeight * 0.5f, -halfZ), new Vector3(segmentX, wallHeight, wallThickness), wall, room);
        CreateBox("West Wall N", center + new Vector3(-halfX, wallHeight * 0.5f, halfZ - segmentZ * 0.5f), new Vector3(wallThickness, wallHeight, segmentZ), wall, room);
        CreateBox("West Wall S", center + new Vector3(-halfX, wallHeight * 0.5f, -halfZ + segmentZ * 0.5f), new Vector3(wallThickness, wallHeight, segmentZ), wall, room);
        CreateBox("East Wall N", center + new Vector3(halfX, wallHeight * 0.5f, halfZ - segmentZ * 0.5f), new Vector3(wallThickness, wallHeight, segmentZ), wall, room);
        CreateBox("East Wall S", center + new Vector3(halfX, wallHeight * 0.5f, -halfZ + segmentZ * 0.5f), new Vector3(wallThickness, wallHeight, segmentZ), wall, room);

        CreateBox("Floor Accent", center + new Vector3(0f, 0.025f, 0f), new Vector3(size.x * 0.55f, 0.05f, 0.18f), trim, room);
    }

    private static void CreateRepairStation(string stationName, Vector3 position, RepairSystem repairSystem, Material material, Transform parent)
    {
        GameObject station = CreateBox(stationName, position, new Vector3(1.5f, 2f, 1.2f), material, parent);
        RepairStation repairStation = station.AddComponent<RepairStation>();
        repairStation.Configure(repairSystem, stationName, 34f, station.GetComponent<Renderer>());
    }

    private static PlayerController CreatePlayer(Material fallbackMaterial, Material bodyMaterial, Material eyeMaterial, Material hairMaterial, RuntimeAnimatorController animatorController, out InteractionSystem interaction)
    {
        GameObject player = new("LOCAL_PLAYER");
        player.transform.position = new Vector3(0f, 0f, -2f);

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 2f;
        characterController.radius = 0.45f;
        characterController.center = Vector3.up;
        characterController.stepOffset = 0.3f;
        CreateScientistVisual(player.transform, MaleCharacterPath, fallbackMaterial, bodyMaterial, eyeMaterial, hairMaterial, animatorController);
        interaction = player.AddComponent<InteractionSystem>();
        return player.AddComponent<PlayerController>();
    }

    private static void CreateScientistNpc(string name, string label, string modelPath, Vector3 position, Quaternion rotation, Material bodyMaterial, Material eyeMaterial, Material hairMaterial, RuntimeAnimatorController animatorController, Transform parent)
    {
        GameObject npc = new(name);
        npc.transform.SetParent(parent);
        npc.transform.SetPositionAndRotation(position, rotation);
        CreateScientistVisual(npc.transform, modelPath, bodyMaterial, bodyMaterial, eyeMaterial, hairMaterial, animatorController);
        CreateResearcherLabel(npc.transform, label);
        CapsuleCollider collider = npc.AddComponent<CapsuleCollider>();
        collider.height = 1.8f;
        collider.radius = 0.35f;
        collider.center = Vector3.up * 0.9f;
    }

    private static void CreateScientistVisual(Transform owner, string modelPath, Material fallbackMaterial, Material bodyMaterial, Material eyeMaterial, Material hairMaterial, RuntimeAnimatorController animatorController)
    {
        Transform presentation = new GameObject("SCIENTIST_PRESENTATION").transform;
        presentation.SetParent(owner, false);

        GameObject characterPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
        if (characterPrefab != null)
        {
            GameObject character = (GameObject)PrefabUtility.InstantiatePrefab(characterPrefab);
            character.name = "CC0_HUMANOID_BASE";
            character.transform.SetParent(presentation, false);
            FitImportedModel(character, 1.78f);
            AssignCharacterMaterials(character, bodyMaterial, eyeMaterial, hairMaterial);
            Animator animator = character.GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.runtimeAnimatorController = animatorController;
                animator.applyRootMotion = false;
            }
        }
        else
        {
            GameObject fallback = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            fallback.name = "Character Import Pending";
            fallback.transform.SetParent(presentation, false);
            fallback.transform.localPosition = Vector3.up;
            fallback.GetComponent<Renderer>().sharedMaterial = fallbackMaterial;
            Object.DestroyImmediate(fallback.GetComponent<Collider>());
        }

        presentation.gameObject.AddComponent<ScientistPresentation>();
    }

    private static void CreateResearcherLabel(Transform parent, string value)
    {
        GameObject labelObject = new("IDENTITY_LABEL", typeof(TextMesh), typeof(ScientistLabel));
        labelObject.transform.SetParent(parent, false);
        labelObject.transform.localPosition = new Vector3(0f, 2.08f, 0f);
        TextMesh label = labelObject.GetComponent<TextMesh>();
        label.text = value;
        label.anchor = TextAnchor.MiddleCenter;
        label.alignment = TextAlignment.Center;
        label.fontSize = 48;
        label.characterSize = 0.035f;
        label.color = new Color(0.3f, 0.9f, 1f);
    }

    private static void AssignCharacterMaterials(GameObject character, Material bodyMaterial, Material eyeMaterial, Material hairMaterial)
    {
        foreach (Renderer renderer in character.GetComponentsInChildren<Renderer>(true))
        {
            Material[] source = renderer.sharedMaterials;
            Material[] replacements = new Material[source.Length];
            for (int i = 0; i < source.Length; i++)
            {
                string materialName = source[i] != null ? source[i].name.ToLowerInvariant() : string.Empty;
                replacements[i] = materialName.Contains("eye") ? eyeMaterial : materialName.Contains("hair") || materialName.Contains("brow") ? hairMaterial : bodyMaterial;
            }
            renderer.sharedMaterials = replacements;
        }
    }

    private static RuntimeAnimatorController LoadOrCreateScientistAnimator()
    {
        AnimationClip idle = null;
        AnimationClip walk = null;
        foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(AnimationLibraryPath))
        {
            if (asset is not AnimationClip clip || clip.name.StartsWith("__preview", System.StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (clip.name.EndsWith("Idle_Loop", System.StringComparison.OrdinalIgnoreCase))
            {
                idle = clip;
            }
            else if (clip.name.EndsWith("Walk_Loop", System.StringComparison.OrdinalIgnoreCase))
            {
                walk = clip;
            }
        }

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(AnimatorControllerPath);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(AnimatorControllerPath);
        }

        AnimatorControllerParameter speed = System.Array.Find(controller.parameters, parameter => parameter.name == "Speed");
        if (speed == null)
        {
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        }

        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;
        foreach (ChildAnimatorState state in stateMachine.states)
        {
            stateMachine.RemoveState(state.state);
        }

        BlendTree locomotion = new()
        {
            name = "Scientist Locomotion",
            blendType = BlendTreeType.Simple1D,
            blendParameter = "Speed",
            useAutomaticThresholds = false
        };
        AssetDatabase.AddObjectToAsset(locomotion, controller);
        if (idle != null)
        {
            locomotion.AddChild(idle, 0f);
        }
        if (walk != null)
        {
            locomotion.AddChild(walk, 1f);
        }

        AnimatorState locomotionState = stateMachine.AddState("LOCOMOTION");
        locomotionState.motion = locomotion;
        stateMachine.defaultState = locomotionState;
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void FitImportedModel(GameObject instance, float targetHeight)
    {
        Bounds bounds = CalculateRendererBounds(instance);
        if (bounds.size.y <= 0.001f)
        {
            return;
        }

        float scale = targetHeight / bounds.size.y;
        instance.transform.localScale *= scale;
        bounds = CalculateRendererBounds(instance);
        Vector3 localMinimum = instance.transform.parent != null ? instance.transform.parent.InverseTransformPoint(bounds.min) : bounds.min;
        instance.transform.localPosition += Vector3.up * -localMinimum.y;
    }

    private static Bounds CalculateRendererBounds(GameObject instance)
    {
        Renderer[] renderers = instance.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            return new Bounds(instance.transform.position, Vector3.zero);
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }
        return bounds;
    }

    private static void SetRendererMaterial(GameObject instance, Material material)
    {
        foreach (Renderer renderer in instance.GetComponentsInChildren<Renderer>(true))
        {
            Material[] replacements = new Material[renderer.sharedMaterials.Length];
            for (int i = 0; i < replacements.Length; i++)
            {
                replacements[i] = material;
            }
            renderer.sharedMaterials = replacements;
        }
    }

    private static FollowCamera CreateCamera(Transform target)
    {
        GameObject cameraObject = new("MAIN_CAMERA", typeof(Camera), typeof(AudioListener), typeof(FollowCamera));
        cameraObject.tag = "MainCamera";
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.fieldOfView = 56f;
        camera.nearClipPlane = 0.2f;
        camera.farClipPlane = 65f;
        camera.backgroundColor = new Color(0.015f, 0.02f, 0.035f);
        UniversalAdditionalCameraData cameraData = camera.GetUniversalAdditionalCameraData();
        cameraData.renderPostProcessing = true;
        cameraData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        FollowCamera follow = cameraObject.GetComponent<FollowCamera>();
        follow.Configure(target);
        return follow;
    }

    private static void CreateLighting(Transform parent, out Light[] normalLights, out Light[] emergencyLights)
    {
        List<Light> normal = new();
        List<Light> emergency = new();
        Vector3[] positions =
        {
            new(0f, 4f, 0f), new(-13f, 4f, 0f), new(13f, 4f, 0f),
            new(0f, 4f, 12f), new(-13f, 4f, 12f), new(13f, 4f, 12f)
        };

        foreach (Vector3 position in positions)
        {
            Light normalLight = CreatePointLight("Cool Laboratory Light", position, new Color(0.45f, 0.72f, 1f), 8f, 18f, parent);
            normal.Add(normalLight);
            Light emergencyLight = CreatePointLight("Emergency Red Light", position + new Vector3(0f, -0.4f, 0f), new Color(1f, 0.06f, 0.04f), 12f, 15f, parent);
            emergencyLight.enabled = false;
            emergency.Add(emergencyLight);
        }

        normalLights = normal.ToArray();
        emergencyLights = emergency.ToArray();
    }

    private static void CreatePostProcessing()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VolumeProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "Containment Laboratory Grade";
            AssetDatabase.CreateAsset(profile, VolumeProfilePath);
        }

        Bloom bloom = GetOrAddOverride<Bloom>(profile);
        bloom.intensity.Override(0.42f);
        bloom.threshold.Override(1.05f);

        ColorAdjustments color = GetOrAddOverride<ColorAdjustments>(profile);
        color.postExposure.Override(0.15f);
        color.contrast.Override(13f);
        color.saturation.Override(-7f);

        Vignette vignette = GetOrAddOverride<Vignette>(profile);
        vignette.intensity.Override(0.24f);
        vignette.smoothness.Override(0.52f);

        Tonemapping tonemapping = GetOrAddOverride<Tonemapping>(profile);
        tonemapping.mode.Override(TonemappingMode.ACES);

        GameObject volumeObject = new("GLOBAL_POST_PROCESSING", typeof(Volume));
        Volume volume = volumeObject.GetComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1f;
        volume.sharedProfile = profile;
        EditorUtility.SetDirty(profile);
    }

    private static T GetOrAddOverride<T>(VolumeProfile profile) where T : VolumeComponent
    {
        if (profile.TryGet(out T component))
        {
            return component;
        }
        return profile.Add<T>(true);
    }

    private static Light CreatePointLight(string name, Vector3 position, Color color, float intensity, float range, Transform parent)
    {
        GameObject lightObject = new(name, typeof(Light));
        lightObject.transform.SetParent(parent);
        lightObject.transform.position = position;
        Light light = lightObject.GetComponent<Light>();
        light.type = LightType.Point;
        light.color = color;
        light.intensity = intensity;
        light.range = range;
        light.shadows = LightShadows.None;
        return light;
    }

    private static GameObject[] CreateSecurityDoors(Transform parent, Material material)
    {
        Vector3[] positions = { new(-7.5f, 1.2f, 0f), new(7.5f, 1.2f, 0f), new(0f, 1.2f, 7f) };
        GameObject[] doors = new GameObject[positions.Length];
        for (int i = 0; i < positions.Length; i++)
        {
            doors[i] = CreateBox($"Lockdown Door {i + 1}", positions[i], new Vector3(0.45f, 2.4f, 3f), material, parent);
            doors[i].SetActive(false);
        }

        return doors;
    }

    private static HudController CreateHud(out Text repairText, out Text timerText, out Text promptText, out Text stateText, out Image interactionFill)
    {
        GameObject canvasObject = new("HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(HudController));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);

        repairText = CreateText("Repair", canvasObject.transform, "LAB REPAIR: 00%", 30, TextAnchor.UpperLeft, new Vector2(28f, -24f), new Vector2(520f, 54f), new Vector2(0f, 1f));
        timerText = CreateText("Timer", canvasObject.transform, "STERILIZATION: 08:00", 30, TextAnchor.UpperRight, new Vector2(-28f, -24f), new Vector2(520f, 54f), new Vector2(1f, 1f));
        CreateText("Objective", canvasObject.transform, "OBJECTIVE // RESTORE 3 LAB SYSTEMS", 23, TextAnchor.UpperCenter, new Vector2(0f, -25f), new Vector2(780f, 44f), new Vector2(0.5f, 1f));
        CreateText("Controls", canvasObject.transform, "WASD  MOVE   •   HOLD E  INTERACT", 18, TextAnchor.LowerRight, new Vector2(-28f, 24f), new Vector2(620f, 40f), new Vector2(1f, 0f));
        CreateText("Reticle", canvasObject.transform, "+", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(40f, 40f), new Vector2(0.5f, 0.5f));
        promptText = CreateText("Interaction Prompt", canvasObject.transform, string.Empty, 27, TextAnchor.MiddleCenter, new Vector2(0f, 105f), new Vector2(900f, 60f), new Vector2(0.5f, 0f));
        stateText = CreateText("State Message", canvasObject.transform, string.Empty, 42, TextAnchor.MiddleCenter, new Vector2(0f, -100f), new Vector2(1200f, 90f), new Vector2(0.5f, 1f));
        stateText.color = new Color(1f, 0.28f, 0.22f);

        GameObject fillObject = new("Interaction Progress", typeof(RectTransform), typeof(Image));
        fillObject.transform.SetParent(canvasObject.transform, false);
        RectTransform fillRect = fillObject.GetComponent<RectTransform>();
        fillRect.anchorMin = fillRect.anchorMax = new Vector2(0.5f, 0f);
        fillRect.pivot = new Vector2(0.5f, 0.5f);
        fillRect.anchoredPosition = new Vector2(0f, 75f);
        fillRect.sizeDelta = new Vector2(420f, 10f);
        interactionFill = fillObject.GetComponent<Image>();
        interactionFill.color = new Color(0.1f, 0.85f, 1f, 0.9f);
        interactionFill.type = Image.Type.Filled;
        interactionFill.fillMethod = Image.FillMethod.Horizontal;
        interactionFill.fillAmount = 0f;

        return canvasObject.GetComponent<HudController>();
    }

    private static Text CreateText(string name, Transform parent, string value, int fontSize, TextAnchor alignment, Vector2 position, Vector2 size, Vector2 anchor)
    {
        GameObject textObject = new(name, typeof(RectTransform), typeof(Text), typeof(Outline));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        Text text = textObject.GetComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = alignment;
        text.color = new Color(0.78f, 0.94f, 1f);
        Outline outline = textObject.GetComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);
        return text;
    }

    private static GameObject CreateBox(string name, Vector3 position, Vector3 scale, Material material, Transform parent)
    {
        GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
        box.name = name;
        box.transform.SetParent(parent);
        box.transform.position = position;
        box.transform.localScale = scale;
        box.GetComponent<Renderer>().sharedMaterial = material;
        return box;
    }

    private static MatchConfigSO LoadOrCreateConfig()
    {
        MatchConfigSO config = AssetDatabase.LoadAssetAtPath<MatchConfigSO>(ConfigPath);
        if (config != null)
        {
            return config;
        }

        config = ScriptableObject.CreateInstance<MatchConfigSO>();
        AssetDatabase.CreateAsset(config, ConfigPath);
        return config;
    }

    private static Material LoadOrCreateMaterial(string name, Color baseColor, Color emission)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }

        material.shader = shader;
        material.color = baseColor;
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", baseColor);
        }
        if (emission.maxColorComponent > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
        }
        else
        {
            material.DisableKeyword("_EMISSION");
        }
        EditorUtility.SetDirty(material);

        return material;
    }

    private static Material LoadOrCreateTexturedMaterial(string name, string texturePath, Color tint)
    {
        Material material = LoadOrCreateMaterial(name, tint, Color.black);
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        if (texture != null)
        {
            if (material.HasProperty("_BaseMap"))
            {
                material.SetTexture("_BaseMap", texture);
            }
            else
            {
                material.mainTexture = texture;
            }
        }
        material.SetFloat("_Smoothness", 0.3f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static Material LoadOrCreateScientistMaterial(string name, string texturePath, Color coatColor, Color pantsColor)
    {
        string path = $"{MaterialFolder}/{name}.mat";
        Shader shader = Shader.Find("Containment Protocol/Scientist Uniform");
        if (shader == null)
        {
            return LoadOrCreateTexturedMaterial(name, texturePath, Color.white);
        }

        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(material, path);
        }
        material.shader = shader;
        Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);
        material.SetTexture("_BaseMap", texture);
        material.SetColor("_SkinTint", Color.white);
        material.SetColor("_CoatColor", coatColor);
        material.SetColor("_PantsColor", pantsColor);
        material.SetFloat("_MinHeight", -0.1f);
        material.SetFloat("_MaxHeight", 1.9f);
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
            {
                AssetDatabase.CreateFolder(current, parts[i]);
            }
            current = next;
        }
    }
}

}
