using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class StealthDemoTests
{
    private Keyboard keyboard;
    private Mouse mouse;
    private InputSettings.BackgroundBehavior previousBackgroundBehavior;
    private InputSettings.EditorInputBehaviorInPlayMode previousPlayModeInputBehavior;

    [UnitySetUp]
    public IEnumerator LoadScene()
    {
        previousBackgroundBehavior = InputSystem.settings.backgroundBehavior;
        previousPlayModeInputBehavior = InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        keyboard = InputSystem.AddDevice<Keyboard>();
        mouse = InputSystem.AddDevice<Mouse>();
        yield return SceneManager.LoadSceneAsync("SampleScene");
    }

    [TearDown]
    public void RemoveDevices()
    {
        InputSystem.RemoveDevice(keyboard);
        InputSystem.RemoveDevice(mouse);
        InputSystem.settings.backgroundBehavior = previousBackgroundBehavior;
        InputSystem.settings.editorInputBehaviorInPlayMode = previousPlayModeInputBehavior;
    }

    [UnityTest]
    public IEnumerator CamoTogglesEveryPlayerSlotAndUpdatesHud()
    {
        var all = Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var hud = all.SingleOrDefault(t => t.name == "MGS Demo HUD");
        Assert.That(hud, Is.Not.Null, "The sample scene must have the demo HUD.");
        var icon = hud.Find("ItemWindowHolder").gameObject;
        var info = hud.Find("ItemDescriptionHolder").gameObject;
        var player = GameObject.Find("Player");
        var model = player.GetComponentsInChildren<Transform>(true).Single(t => t.name == "ModelRoot");
        var meshes = model.GetComponentsInChildren<Renderer>(true);
        var originals = meshes.Select(mesh => mesh.sharedMaterials).ToArray();
        var originalShadows = meshes.Select(mesh => mesh.shadowCastingMode).ToArray();
        Assert.That(meshes, Is.Not.Empty);
        Assert.That(originals.SelectMany(slots => slots).All(m => m && m.name != "StealthCamo"), Is.True);
        Assert.That(icon.activeSelf || info.activeSelf, Is.False);

        foreach (var _ in SendKeys(Key.C)) yield return null;
        Assert.That(icon.activeSelf, Is.True, $"C not handled (keyboard enabled: {keyboard.enabled}, pressed: {keyboard.cKey.isPressed}, is current: {Keyboard.current == keyboard}).");
        Assert.That(meshes.SelectMany(mesh => mesh.sharedMaterials).All(m => m && m.name == "StealthCamo"), Is.True);
        Assert.That(meshes.All(mesh => mesh.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.Off), Is.True);
        foreach (var _ in SendKeys(Key.Tab)) yield return null;
        Assert.That(info.activeSelf, Is.True);
        foreach (var _ in SendKeys()) yield return null;
        Assert.That(info.activeSelf, Is.False);
        foreach (var _ in SendKeys(Key.C)) yield return null;
        Assert.That(icon.activeSelf, Is.False);
        for (int i = 0; i < meshes.Length; i++)
        {
            Assert.That(meshes[i].sharedMaterials, Is.EqualTo(originals[i]));
            Assert.That(meshes[i].shadowCastingMode, Is.EqualTo(originalShadows[i]));
        }
    }

    [UnityTest]
    public IEnumerator ClickPointsAndRestartsAlertWithoutChangingItsRestScale()
    {
        var soldier = GameObject.Find("Enemy Soldier");
        Assert.That(soldier, Is.Not.Null, "The sample scene must have the tutorial soldier.");
        var animator = soldier.GetComponent<Animator>();
        var mark = soldier.transform.Find("Exclamation Mark");
        Assert.That(mark.gameObject.activeSelf, Is.False);
        Vector3 rest = mark.localScale;

        foreach (var _ in Click()) yield return null;
        Assert.That(mark.gameObject.activeSelf, Is.True, $"Click not handled (mouse enabled: {mouse.enabled}, is current: {Mouse.current == mouse}).");
        for (int i = 0; i < 10 && !animator.GetCurrentAnimatorStateInfo(0).IsName("Pointing"); i++)
            yield return null;
        Assert.That(animator.GetCurrentAnimatorStateInfo(0).IsName("Pointing"), Is.True);

        yield return new WaitForSeconds(0.6f);
        foreach (var _ in Click()) yield return null;
        yield return new WaitForSeconds(0.5f);
        Assert.That(mark.gameObject.activeSelf, Is.True, "A second click should restart the alert duration.");
        yield return new WaitForSeconds(0.6f);
        Assert.That(mark.gameObject.activeSelf, Is.False);
        Assert.That(mark.localScale, Is.EqualTo(rest));
    }

    private System.Collections.Generic.IEnumerable<int> SendKeys(params Key[] keys)
    {
        keyboard.MakeCurrent();
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        yield return 0;
        yield return 0;
    }

    private System.Collections.Generic.IEnumerable<int> Click()
    {
        mouse.MakeCurrent();
        InputSystem.QueueStateEvent(mouse, new MouseState().WithButton(MouseButton.Left));
        yield return 0;
        yield return 0;
        InputSystem.QueueStateEvent(mouse, new MouseState());
        yield return 0;
        yield return 0;
    }
}
