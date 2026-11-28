using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace MgsStealth.Demo
{
    [RequireComponent(typeof(Animator))]
    [DisallowMultipleComponent]
    public sealed class EnemyAlertDemo : MonoBehaviour
    {
        private static readonly int Pointing = Animator.StringToHash("Base Layer.Pointing");
        private const float ScaleDuration = 0.1f;
        private const float HoldDuration = 0.8f;

        [SerializeField] private Transform alertMark;
        [SerializeField] private Camera viewCamera;

        private Animator animator;
        private Vector3 restScale;
        private Coroutine alert;

        private void Awake()
        {
            animator = GetComponent<Animator>();
            if (!alertMark)
            {
                enabled = false;
                return;
            }

            restScale = alertMark.localScale;
            HideMark();
        }

        private void Update()
        {
            if (Mouse.current?.leftButton.wasPressedThisFrame != true)
                return;

            animator.Play(Pointing, 0, 0f);
            if (alert != null)
                StopCoroutine(alert);
            alert = StartCoroutine(AnimateAlert());
        }

        private void LateUpdate()
        {
            if (viewCamera && alertMark.gameObject.activeSelf)
                alertMark.rotation = viewCamera.transform.rotation;
        }

        private void OnDisable()
        {
            if (alert == null)
                return;

            StopCoroutine(alert);
            alert = null;
            HideMark();
        }

        private IEnumerator AnimateAlert()
        {
            var flatScale = new Vector3(restScale.x * 4f, 0f, restScale.z);
            alertMark.localScale = flatScale;
            alertMark.gameObject.SetActive(true);
            yield return ScaleMark(flatScale, restScale);
            yield return new WaitForSeconds(HoldDuration);
            yield return ScaleMark(restScale, flatScale);
            HideMark();
            alert = null;
        }

        private IEnumerator ScaleMark(Vector3 from, Vector3 to)
        {
            for (float elapsed = 0f; elapsed < ScaleDuration; elapsed += Time.deltaTime)
            {
                alertMark.localScale = Vector3.Lerp(from, to, elapsed / ScaleDuration);
                yield return null;
            }
            alertMark.localScale = to;
        }

        private void HideMark()
        {
            if (!alertMark)
                return;

            alertMark.localScale = restScale;
            alertMark.gameObject.SetActive(false);
        }
    }
}
