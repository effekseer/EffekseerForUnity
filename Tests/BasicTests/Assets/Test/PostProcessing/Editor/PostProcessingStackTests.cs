using Effekseer;
using Effekseer.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

public class PostProcessingStackTests
{
    [TestCase(typeof(PostProcessingStackEffekseerBeforeStackSettings))]
    [TestCase(typeof(PostProcessingStackEffekseerAfterStackSettings))]
    public void VolumeDrawsTheEffectOnlyInStackRenderingMode(System.Type settingsType)
    {
        var settings = EffekseerSettings.Instance;
        bool previousMode = settings.renderAsPostProcessingStack;
        bool systemWasRunning = EffekseerSystem.IsValid;
        var effect = AssetDatabase.LoadAssetAtPath<EffekseerEffectAsset>("Assets/Test/PostProcessing/00.asset");
        Assert.That(effect, Is.Not.Null);
        var volumeObject = new GameObject("Effekseer test volume");
        var profile = ScriptableObject.CreateInstance<PostProcessProfile>();
        var pass = profile.AddSettings(settingsType);
        try
        {
            volumeObject.layer = 30;
            var volume = volumeObject.AddComponent<PostProcessVolume>();
            volume.isGlobal = true;
            volume.sharedProfile = profile;

            EffekseerEditor.instance.InitSystem();
            EffekseerSystem.Instance.LoadEffect(effect);
            var handle = EffekseerSystem.PlayEffect(effect, Vector3.zero);
            try
            {
                handle.layer = 30;
                handle.UpdateHandleToMoveToFrame(20);
                EffekseerSystem.Instance.UpdateRendererState();
                settings.renderAsPostProcessingStack = true;
                pass.enabled.Override(false);
                var background = Capture();
                pass.enabled.Override(true);
                var stack = Capture();

                settings.renderAsPostProcessingStack = false;
                pass.enabled.Override(false);
                var normal = Capture();
                pass.enabled.Override(true);
                var withOverride = Capture();

                Assert.That(background, Is.LessThan(0.5), "Disabling the volume pass should leave the black background");
                Assert.That(stack - background, Is.GreaterThan(1.0), "The volume pass should draw the effect");
                Assert.That(normal - background, Is.GreaterThan(1.0), "The camera should draw the effect");
                Assert.That(withOverride, Is.EqualTo(normal).Within(0.5), "The volume pass should not draw a second copy");
            }
            finally
            {
                handle.Stop();
            }
        }
        finally
        {
            settings.renderAsPostProcessingStack = previousMode;
            if (!systemWasRunning)
                EffekseerEditor.instance.TermSystem();
            Object.DestroyImmediate(volumeObject);
            Object.DestroyImmediate(pass);
            Object.DestroyImmediate(profile);
        }
    }

    // Use a fresh camera for each configuration so attached command buffers cannot leak between captures.
    static double Capture()
    {
        var go = new GameObject("Effekseer test camera");
        go.SetActive(false);
        var target = RenderTexture.GetTemporary(128, 128, 24, RenderTextureFormat.ARGB32);
        var pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        var previousTarget = RenderTexture.active;
        try
        {
            var camera = go.AddComponent<Camera>();
            camera.enabled = false;
            camera.orthographic = true;
            camera.orthographicSize = 5;
            camera.transform.position = Vector3.back * 10;
            camera.cullingMask = 1 << 30;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Color.black;
            camera.allowHDR = false;
            camera.targetTexture = target;
            var layer = go.AddComponent<PostProcessLayer>();
            layer.volumeLayer = 1 << 30;
            layer.volumeTrigger = go.transform;
            layer.Init(AssetDatabase.LoadAssetAtPath<PostProcessResources>(
                "Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset"));
            go.SetActive(true);
            camera.Render();
            RenderTexture.active = target;
            pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            long total = 0;
            foreach (var pixel in pixels.GetPixels32())
                total += pixel.r;
            return (double)total / (target.width * target.height);
        }
        finally
        {
            RenderTexture.active = previousTarget;
            Object.DestroyImmediate(go);
            Object.DestroyImmediate(pixels);
            RenderTexture.ReleaseTemporary(target);
        }
    }
}
