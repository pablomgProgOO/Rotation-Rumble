using System.IO;
using UnityEditor;
using UnityEngine;

// OUTIL D'ÉDITEUR TEMPORAIRE : construit les 16 prefabs de superpouvoirs, avec des effets de particules simples
// créés par code (sans le pack d'effets) : une aura de la couleur de l'élément autour de la toupie, et une explosion
// pour les pouvoirs « premier contact ».
// Menu : Tools > Rotation Rumble > Construire les superpouvoirs.
//
// Ce script ne fait pas partie du jeu (dossier Editor, exclu du build). Une fois les prefabs construits, il peut être
// supprimé : les prefabs, matériaux et la texture restent dans le projet.
//
// Un prefab existant avec le même nom est remplacé (les références vers lui, ex. GameDatabase, sont conservées).
public static class PowerBuilder
{
    private const string Folder = "Assets/Prefabs/Powers";
    private const string FxFolder = "Assets/Prefabs/Powers/Materials";

    // Les effets des pouvoirs sont sous PowerRoot (échelle 0,65) et la toupie (échelle 0,5) : 1 m dans le monde
    // = environ 3 unités locales. Les tailles ci-dessous sont écrites en mètres et multipliées par ce facteur.
    private const float PowerScale = 3f;

    private static Material additive;
    private static Material alphaBlend;

    // Réglages d'un système de particules simple (valeurs en mètres et en secondes).
    private class Fx
    {
        public Color startColor = Color.white;
        public Color endColor = Color.white;
        public float startAlpha = 1f;
        public bool soft;                       // fumée/gaz (transparence normale) au lieu de lumière (additif)
        public float lifetime = 0.5f;
        public float speed = 1f;
        public float size = 0.2f;
        public float endSizeFactor = 1f;        // taille à la fin de la vie (× size)
        public float rate;                      // particules par seconde (effets continus)
        public int burst;                       // particules d'un coup (explosions)
        public float gravity;
        public ParticleSystemShapeType shape = ParticleSystemShapeType.Cone;
        public float angle = 15f;
        public float radius = 0.05f;
        public bool ring;                       // émet seulement sur le bord du cercle (anneau)
        public Vector3 position;
        public Vector3 rotation;
        public float scale = PowerScale;
    }

    // Couleurs d'un élément : début et fin de vie des particules ; soft = fumée (transparence normale) au lieu de lumière.
    private struct Element
    {
        public Color start, end;
        public bool soft;
        public Element(Color startColor, Color endColor, bool isSoft) { start = startColor; end = endColor; soft = isSoft; }
    }

    private static readonly Element Fire = new Element(new Color(1f, 0.75f, 0.2f), new Color(0.9f, 0.15f, 0.02f), false);
    private static readonly Element Wildfire = new Element(new Color(1f, 0.4f, 0.1f), new Color(0.7f, 0.05f, 0f), false);
    private static readonly Element Water = new Element(new Color(0.55f, 0.85f, 1f), new Color(0.1f, 0.4f, 1f), false);
    private static readonly Element Electric = new Element(new Color(1f, 1f, 0.6f), new Color(0.6f, 0.8f, 1f), false);
    private static readonly Element Energy = new Element(new Color(1f, 0.95f, 0.6f), new Color(1f, 0.6f, 0.1f), false);
    private static readonly Element Plasma = new Element(new Color(0.6f, 0.95f, 1f), new Color(0.7f, 0.2f, 1f), false);
    private static readonly Element Poison = new Element(new Color(0.45f, 1f, 0.3f), new Color(0.25f, 0.6f, 0.15f), false);
    private static readonly Element Steam = new Element(Color.white, new Color(0.8f, 0.85f, 0.9f), true);
    private static readonly Element Fog = new Element(new Color(0.85f, 0.92f, 1f), new Color(0.7f, 0.8f, 0.95f), true);
    private static readonly Element Sand = new Element(new Color(0.9f, 0.75f, 0.5f), new Color(0.65f, 0.55f, 0.4f), true);
    private static readonly Element Rock = new Element(new Color(0.6f, 0.45f, 0.3f), new Color(0.4f, 0.3f, 0.2f), true);

    [MenuItem("Tools/Rotation Rumble/Construire les superpouvoirs")]
    private static void BuildAll()
    {
        CreateFolders();
        CreateMaterials();

        // Charge : aura en World, elle laisse une traînée pendant la charge.
        BuildCharge("Power_MuzzleFlash", "Muzzle", "Accélération instantanée", Energy);
        BuildCharge("Power_FlameThrower", "Lance-flammes", "Accélération instantanée de feu", Fire);
        BuildCharge("Power_PressurisedSteam", "Vapeur sous pression", "Accélérateur de vapeur", Steam);

        // Boost de poids
        BuildBoost("Power_LargeFlames", "Grandes flammes", "Augmentation de poids par le feu", Fire);
        BuildBoost("Power_BigSplash", "Grande vague", "Augmentation de poids par l'eau", Water);

        // Régénération de stamina
        BuildRegen("Power_FireBall", "Boule de feu", "Régénération de feu", Fire);
        BuildRegen("Power_WaterLeak", "Fuite d'eau", "Régénération d'eau", Water);
        BuildRegen("Power_LightningStormCloud", "Nuage d'orage", "Régénération d'électricité", Electric);

        // Explosion au premier contact (avec effet d'état pour certains)
        BuildArmedHit("Power_DustExplosion", "Explosion de sable", "Explosion de sable au premier contact", Sand, 25, 8, StatusEffectType.None, 0);
        BuildArmedHit("Power_SmallExplosion", "Explosion de feu", "Explosion de feu au premier contact", Fire, 25, 8, StatusEffectType.None, 0);
        BuildArmedHit("Power_PlasmaExplosion", "Explosion plasma", "Explosion au premier contact", Plasma, 30, 8, StatusEffectType.None, 0);
        BuildArmedHit("Power_EarthShatter", "Éclat de roche", "Frappe de roche : gros recul", Rock, 20, 14, StatusEffectType.None, 0);
        BuildArmedHit("Power_WildFire", "Feu de forêt", "Frappe de feu : gros dégâts", Wildfire, 35, 6, StatusEffectType.None, 0);
        BuildArmedHit("Power_PoisonGas", "Gaz toxique", "Frappe empoisonnée", Poison, 10, 6, StatusEffectType.Poison, 4f);
        BuildArmedHit("Power_DustStorm", "Tempête de sable", "Frappe de sable qui ralentit", Sand, 10, 6, StatusEffectType.Slow, 0.5f);
        BuildArmedHit("Power_GroundFog", "Brouillard", "Frappe de vapeur qui allège", Fog, 10, 6, StatusEffectType.Lighten, 0.6f);


        AssetDatabase.SaveAssets();
        Debug.Log("PowerBuilder : 16 superpouvoirs construits dans " + Folder);
    }

    // ---------- Un prefab par type de pouvoir ----------

    private static void BuildCharge(string fileName, string displayName, string description, Element element)
    {
        GameObject root = new GameObject(fileName);
        ChargePower power = root.AddComponent<ChargePower>();
        ParticleSystem aura = CreateAura(root.transform, element, true);
        SavePower(root, power, displayName, description, 1, AiUseRange.Far, aura);
    }

    private static void BuildBoost(string fileName, string displayName, string description, Element element)
    {
        GameObject root = new GameObject(fileName);
        BoostPower power = root.AddComponent<BoostPower>();
        ParticleSystem aura = CreateAura(root.transform, element, false);
        SavePower(root, power, displayName, description, 1, AiUseRange.Close, aura);
    }

    private static void BuildRegen(string fileName, string displayName, string description, Element element)
    {
        GameObject root = new GameObject(fileName);
        RegenPower power = root.AddComponent<RegenPower>();
        ParticleSystem aura = CreateAura(root.transform, element, false);
        SavePower(root, power, displayName, description, 2, AiUseRange.LowStamina, aura);
    }

    private static void BuildArmedHit(string fileName, string displayName, string description, Element element,
        float bonusDamage, float knockback, StatusEffectType status, float magnitude)
    {
        GameObject root = new GameObject(fileName);
        ArmedHitPower power = root.AddComponent<ArmedHitPower>();
        ParticleSystem aura = CreateAura(root.transform, element, false);

        // Explosion au point de contact : World, pour qu'elle reste sur place même si la toupie repart.
        Fx burst = new Fx { soft = element.soft, startColor = element.start, endColor = element.end,
            lifetime = 0.7f, speed = 5f * EffectSize, size = 0.35f * EffectSize, endSizeFactor = element.soft ? 2.5f : 0.3f,
            burst = 90, shape = ParticleSystemShapeType.Sphere, radius = 0.15f * EffectSize };
        ParticleSystem explosion = CreateParticles(root.transform, "Explosion", burst, false, true);

        SerializedObject data = new SerializedObject(power);
        data.FindProperty("bonusDamage").floatValue = bonusDamage;
        data.FindProperty("knockbackImpulse").floatValue = knockback;
        data.FindProperty("statusEffect.type").enumValueIndex = (int)status;
        data.FindProperty("statusEffect.duration").floatValue = status == StatusEffectType.None ? 0 : 3f;
        data.FindProperty("statusEffect.magnitude").floatValue = magnitude;
        data.FindProperty("explosion").objectReferenceValue = explosion;
        data.ApplyModifiedPropertiesWithoutUndo();

        SavePower(root, power, displayName, description, 2, AiUseRange.Close, aura);
    }

    // Taille des auras et des explosions (1 = normal). Monter cette valeur pour des effets encore plus visibles.
    private const float EffectSize = 1f;

    // Aura : un anneau de particules lumineuses qui monte autour de la toupie, une grande lueur au centre et des
    // étincelles projetées vers l'extérieur (enfants, joués en même temps). Toutes les auras ont la même forme :
    // seule la couleur change selon l'élément. Elles utilisent toujours le matériau lumineux (additif), même pour
    // la vapeur, le sable ou la roche, pour rester bien visibles sur le sol sombre de l'arène.
    private static ParticleSystem CreateAura(Transform parent, Element element, bool trail)
    {
        Fx ring = new Fx { startColor = element.start, endColor = element.end,
            lifetime = 0.8f, speed = 1.4f * EffectSize, size = 0.3f * EffectSize, endSizeFactor = 0.2f,
            rate = 120, angle = 10, radius = 0.55f * EffectSize, ring = true, rotation = new Vector3(-90, 0, 0) };
        ParticleSystem aura = CreateParticles(parent, "Aura", ring, true, trail);

        Fx glow = new Fx { startColor = element.start, endColor = element.end,
            startAlpha = 0.6f, lifetime = 0.4f, speed = 0f, size = 1.8f * EffectSize, endSizeFactor = 1.3f, rate = 20,
            shape = ParticleSystemShapeType.Sphere, radius = 0.01f, position = new Vector3(0, 0, 0.2f) };
        CreateParticles(aura.transform, "Glow", glow, true, trail);

        Fx sparks = new Fx { startColor = Color.white, endColor = element.start,
            lifetime = 0.5f, speed = 2.5f * EffectSize, size = 0.12f * EffectSize, endSizeFactor = 0.1f, rate = 40,
            shape = ParticleSystemShapeType.Sphere, radius = 0.3f * EffectSize, position = new Vector3(0, 0, 0.2f) };
        CreateParticles(aura.transform, "Sparks", sparks, true, trail);
        return aura;
    }

    private static void SavePower(GameObject root, SuperPower power, string displayName, string description,
        int gaugeCost, AiUseRange aiRange, ParticleSystem effect)
    {
        SerializedObject data = new SerializedObject(power);
        data.FindProperty("displayName").stringValue = displayName;
        data.FindProperty("description").stringValue = description;
        data.FindProperty("gaugeCost").intValue = gaugeCost;
        data.FindProperty("aiUseRange").enumValueIndex = (int)aiRange;
        data.FindProperty("effect").objectReferenceValue = effect;
        data.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, Folder + "/" + root.name + ".prefab");
        Object.DestroyImmediate(root);
    }

    // ---------- Particules ----------

    private static ParticleSystem CreateParticles(Transform parent, string name, Fx fx, bool loop, bool world,
        bool playOnAwake = false)
    {
        GameObject effectObject = new GameObject(name);
        effectObject.transform.SetParent(parent, false);
        effectObject.transform.localPosition = fx.position * fx.scale;
        effectObject.transform.localRotation = Quaternion.Euler(fx.rotation);

        ParticleSystem particles = effectObject.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particles.main;
        main.duration = loop ? 1f : 0.5f;
        main.loop = loop;
        main.playOnAwake = playOnAwake;
        main.startLifetime = fx.lifetime;
        main.startSpeed = fx.speed * fx.scale;
        main.startSize = fx.size * fx.scale;
        main.startColor = new Color(1f, 1f, 1f, fx.startAlpha); // la couleur vient de Color over Lifetime
        main.gravityModifier = fx.gravity;
        main.simulationSpace = world ? ParticleSystemSimulationSpace.World : ParticleSystemSimulationSpace.Local;
        // Hierarchy : l'effet suit l'échelle de ses parents (PowerRoot, toupie, intensité du pool).
        main.scalingMode = ParticleSystemScalingMode.Hierarchy;
        main.maxParticles = 500;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = fx.rate;
        if (fx.burst > 0)
            emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)fx.burst) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = fx.shape;
        shape.angle = fx.angle;
        shape.radius = Mathf.Max(0.01f, fx.radius * fx.scale);
        shape.radiusThickness = fx.ring ? 0f : 1f;

        // Couleur : de la couleur de départ à la couleur de fin, en s'effaçant.
        ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(fx.startColor, 0f), new GradientColorKey(fx.endColor, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        colorOverLifetime.color = gradient;

        ParticleSystem.SizeOverLifetimeModule sizeOverLifetime = particles.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, fx.endSizeFactor));

        ParticleSystemRenderer particleRenderer = effectObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sharedMaterial = fx.soft ? alphaBlend : additive;

        return particles;
    }

    // ---------- Matériaux et texture ----------

    private static void CreateFolders()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Prefabs", "Powers");
        if (!AssetDatabase.IsValidFolder(FxFolder))
            AssetDatabase.CreateFolder(Folder, "Materials");
    }

    private static void CreateMaterials()
    {
        Texture2D dot = CreateSoftDotTexture();
        additive = CreateParticleMaterial("M_Particle_Glow", dot, true);
        alphaBlend = CreateParticleMaterial("M_Particle_Smoke", dot, false);
    }

    // Petit point flou (blanc au centre, transparent au bord) utilisé par toutes les particules.
    private static Texture2D CreateSoftDotTexture()
    {
        string path = FxFolder + "/T_SoftDot.png";
        const int size = 64;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = (x + 0.5f) / size * 2f - 1f;
                float dy = (y + 0.5f) / size * 2f - 1f;
                float alpha = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * alpha));
            }
        }
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);

        AssetDatabase.ImportAsset(path);
        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.alphaIsTransparency = true;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Matériau URP « Particles/Unlit » transparent : additif (feu, lumière) ou normal (fumée, gaz).
    private static Material CreateParticleMaterial(string name, Texture2D texture, bool glow)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");

        Material material = new Material(shader);
        material.SetTexture("_BaseMap", texture);
        material.SetTexture("_MainTex", texture);
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Surface", 1f);                  // Transparent
        material.SetFloat("_Blend", glow ? 2f : 0f);        // Additive ou Alpha
        material.SetFloat("_SrcBlend", 5f);                 // SrcAlpha
        material.SetFloat("_DstBlend", glow ? 1f : 10f);    // One ou OneMinusSrcAlpha
        material.SetFloat("_SrcBlendAlpha", 1f);
        material.SetFloat("_DstBlendAlpha", glow ? 1f : 10f);
        material.SetFloat("_ZWrite", 0f);
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.renderQueue = 3000;

        return SaveMaterial(material, name);
    }

    private static Material SaveMaterial(Material material, string name)
    {
        string path = FxFolder + "/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null)
        {
            existing.shader = material.shader;
            existing.CopyPropertiesFromMaterial(material);
            existing.shaderKeywords = material.shaderKeywords;
            existing.renderQueue = material.renderQueue;
            EditorUtility.SetDirty(existing);
            Object.DestroyImmediate(material);
            return existing;
        }

        AssetDatabase.CreateAsset(material, path);
        return material;
    }
}
