using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace MgsStealth.Demo
{
    [DisallowMultipleComponent]
    public sealed class PlayerStealthCamo : MonoBehaviour
    {
        [SerializeField] private Renderer[] bodyRenderers;
        [SerializeField] private Material camoMaterial;
        [SerializeField] private GameObject equippedIcon;
        [SerializeField] private GameObject itemDescription;

        private Material[][] originalMaterials;
        private Material[][] camoMaterials;
        private ShadowCastingMode[] originalShadows;
        private bool equipped;

        private void Awake()
        {
            if (!camoMaterial || bodyRenderers == null || bodyRenderers.Length == 0)
            {
                enabled = false;
                return;
            }

            originalMaterials = new Material[bodyRenderers.Length][];
            camoMaterials = new Material[bodyRenderers.Length][];
            originalShadows = new ShadowCastingMode[bodyRenderers.Length];
            for (int i = 0; i < bodyRenderers.Length; i++)
            {
                if (!bodyRenderers[i])
                    continue;

                originalMaterials[i] = bodyRenderers[i].sharedMaterials;
                originalShadows[i] = bodyRenderers[i].shadowCastingMode;
                camoMaterials[i] = new Material[originalMaterials[i].Length];
                System.Array.Fill(camoMaterials[i], camoMaterial);
            }

            SetEquipped(false);
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard?.cKey.wasPressedThisFrame == true)
                SetEquipped(!equipped);

            var showDescription = equipped && keyboard?.tabKey.isPressed == true;
            if (itemDescription && itemDescription.activeSelf != showDescription)
                itemDescription.SetActive(showDescription);
        }

        private void OnDisable()
        {
            if (equipped)
                SetEquipped(false);
        }

        private void SetEquipped(bool value)
        {
            equipped = value;
            for (int i = 0; i < bodyRenderers.Length; i++)
            {
                if (!bodyRenderers[i])
                    continue;

                bodyRenderers[i].sharedMaterials = value ? camoMaterials[i] : originalMaterials[i];
                bodyRenderers[i].shadowCastingMode = value ? ShadowCastingMode.Off : originalShadows[i];
            }

            if (equippedIcon)
                equippedIcon.SetActive(value);
            if (!value && itemDescription)
                itemDescription.SetActive(false);
        }
    }
}

