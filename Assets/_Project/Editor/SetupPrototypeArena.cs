#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SetupPrototypeArena
{
    [MenuItem("Tools/Setup Prototype Arena")]
    public static void Setup()
    {
        string scenePath = "Assets/_Project/Scenes/PrototypeArena.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

        // 0. Ensure Build Settings contains PrototypeArena
        var scenes = EditorBuildSettings.scenes.ToList();
        if (!scenes.Any(s => s.path == scenePath))
        {
            scenes.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"Added {scenePath} to EditorBuildSettings.");
        }

        // 1. Setup Player
        GameObject player = GameObject.Find("Player");
        if (player == null)
        {
            Debug.LogError("Player object not found in scene!");
            return;
        }

        player.tag = "Player";

        // Rigidbody2D
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb == null) playerRb = player.AddComponent<Rigidbody2D>();
        playerRb.bodyType = RigidbodyType2D.Dynamic;
        playerRb.gravityScale = 0f;
        playerRb.linearDamping = 0f;
        playerRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // BoxCollider2D
        BoxCollider2D playerCol = player.GetComponent<BoxCollider2D>();
        if (playerCol == null) playerCol = player.AddComponent<BoxCollider2D>();

        // PlayerMovement
        PlayerMovement movement = player.GetComponent<PlayerMovement>();
        if (movement == null) movement = player.AddComponent<PlayerMovement>();

        // AimPivot & Indicator
        Transform aimPivot = player.transform.Find("AimPivot");
        if (aimPivot == null)
        {
            GameObject pivotGo = new GameObject("AimPivot");
            pivotGo.transform.SetParent(player.transform);
            pivotGo.transform.localPosition = Vector3.zero;
            aimPivot = pivotGo.transform;
        }

        Transform aimIndicator = aimPivot.Find("AimIndicator");
        if (aimIndicator == null)
        {
            GameObject indGo = new GameObject("AimIndicator");
            indGo.transform.SetParent(aimPivot);
            indGo.transform.localPosition = new Vector3(0.8f, 0, 0);
            indGo.transform.localScale = new Vector3(0.35f, 0.15f, 1f);
            var indSr = indGo.AddComponent<SpriteRenderer>();
            var pSr = player.GetComponent<SpriteRenderer>();
            if (pSr != null)
            {
                indSr.sprite = pSr.sprite;
                indSr.sharedMaterial = pSr.sharedMaterial;
            }
            indSr.color = Color.white;
            aimIndicator = indGo.transform;
        }

        // PlayerAim
        PlayerAim aim = player.GetComponent<PlayerAim>();
        if (aim == null) aim = player.AddComponent<PlayerAim>();
        var aimSo = new SerializedObject(aim);
        var pivotProp = aimSo.FindProperty("aimPivot");
        if (pivotProp != null) pivotProp.objectReferenceValue = aimPivot;
        aimSo.ApplyModifiedProperties();

        // PlayerHealth
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health == null) health = player.AddComponent<PlayerHealth>();
        var healthSo = new SerializedObject(health);
        var healthProp = healthSo.FindProperty("maxHealth");
        if (healthProp != null) healthProp.intValue = 5;
        healthSo.ApplyModifiedProperties();

        // 2. Setup Arena Walls
        GameObject arena = GameObject.Find("Arena");
        if (arena == null)
        {
            arena = new GameObject("Arena");
            arena.transform.position = Vector3.zero;
        }

        Sprite squareSprite = player.GetComponent<SpriteRenderer>()?.sprite;
        Material litMaterial = player.GetComponent<SpriteRenderer>()?.sharedMaterial;

        CreateWall(arena.transform, "WallTop", new Vector3(0, 5, 0), new Vector3(18, 0.5f, 1), squareSprite, litMaterial);
        CreateWall(arena.transform, "WallBottom", new Vector3(0, -5, 0), new Vector3(18, 0.5f, 1), squareSprite, litMaterial);
        CreateWall(arena.transform, "WallLeft", new Vector3(-9, 0, 0), new Vector3(0.5f, 10, 1), squareSprite, litMaterial);
        CreateWall(arena.transform, "WallRight", new Vector3(9, 0, 0), new Vector3(0.5f, 10, 1), squareSprite, litMaterial);

        // 3. Setup Enemy
        GameObject enemy = GameObject.Find("Enemy");
        if (enemy == null)
        {
            enemy = new GameObject("Enemy");
        }
        enemy.transform.position = new Vector3(3, 0, 0);
        enemy.transform.localScale = new Vector3(0.8f, 0.8f, 1f);

        SpriteRenderer enemySr = enemy.GetComponent<SpriteRenderer>();
        if (enemySr == null) enemySr = enemy.AddComponent<SpriteRenderer>();
        enemySr.color = Color.red;
        if (litMaterial != null) enemySr.sharedMaterial = litMaterial;

        // Try load Circle sprite from GUID or fallback to square
        string circlePath = AssetDatabase.GUIDToAssetPath("a86470a33a6bf42c4b3595704624658b");
        Sprite circleSprite = null;
        if (!string.IsNullOrEmpty(circlePath))
        {
            var assets = AssetDatabase.LoadAllAssetsAtPath(circlePath);
            circleSprite = assets.OfType<Sprite>().FirstOrDefault();
        }
        if (circleSprite == null)
        {
            string[] guids = AssetDatabase.FindAssets("Circle t:Sprite");
            if (guids.Length > 0)
            {
                var assets = AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guids[0]));
                circleSprite = assets.OfType<Sprite>().FirstOrDefault();
            }
        }
        if (circleSprite != null)
        {
            enemySr.sprite = circleSprite;
        }
        else if (squareSprite != null)
        {
            enemySr.sprite = squareSprite;
        }

        // Rigidbody2D
        Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
        if (enemyRb == null) enemyRb = enemy.AddComponent<Rigidbody2D>();
        enemyRb.bodyType = RigidbodyType2D.Dynamic;
        enemyRb.gravityScale = 0f;
        enemyRb.linearDamping = 0f;
        enemyRb.constraints = RigidbodyConstraints2D.FreezeRotation;

        // CircleCollider2D
        CircleCollider2D enemyCol = enemy.GetComponent<CircleCollider2D>();
        if (enemyCol == null) enemyCol = enemy.AddComponent<CircleCollider2D>();
        enemyCol.radius = 0.5f;

        // EnemyChaser
        EnemyChaser chaser = enemy.GetComponent<EnemyChaser>();
        if (chaser == null) chaser = enemy.AddComponent<EnemyChaser>();
        var chaserSo = new SerializedObject(chaser);
        var targetProp = chaserSo.FindProperty("target");
        if (targetProp != null) targetProp.objectReferenceValue = player.transform;
        var speedProp = chaserSo.FindProperty("moveSpeed");
        if (speedProp != null) speedProp.floatValue = 2.5f;
        var stopProp = chaserSo.FindProperty("stopDistance");
        if (stopProp != null) stopProp.floatValue = 0.6f;
        chaserSo.ApplyModifiedProperties();

        // EnemyContactDamage
        EnemyContactDamage contactDamage = enemy.GetComponent<EnemyContactDamage>();
        if (contactDamage == null) contactDamage = enemy.AddComponent<EnemyContactDamage>();
        var damageSo = new SerializedObject(contactDamage);
        var dmgProp = damageSo.FindProperty("damage");
        if (dmgProp != null) dmgProp.intValue = 1;
        var cdProp = damageSo.FindProperty("damageCooldown");
        if (cdProp != null) cdProp.floatValue = 1f;
        damageSo.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("PrototypeArena setup complete!");
    }

    private static void CreateWall(Transform parent, string name, Vector3 pos, Vector3 scale, Sprite sprite, Material mat)
    {
        Transform wallTrans = parent.Find(name);
        GameObject wallGo;
        if (wallTrans == null)
        {
            wallGo = new GameObject(name);
            wallGo.transform.SetParent(parent);
        }
        else
        {
            wallGo = wallTrans.gameObject;
        }

        wallGo.transform.position = pos;
        wallGo.transform.localScale = scale;

        SpriteRenderer sr = wallGo.GetComponent<SpriteRenderer>();
        if (sr == null) sr = wallGo.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        if (mat != null) sr.sharedMaterial = mat;
        sr.color = new Color(0.4f, 0.4f, 0.4f, 1f);

        BoxCollider2D col = wallGo.GetComponent<BoxCollider2D>();
        if (col == null) col = wallGo.AddComponent<BoxCollider2D>();
        col.size = Vector2.one;
    }
}
#endif
