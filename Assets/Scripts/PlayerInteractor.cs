using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts
{
    internal class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] Camera playerCamera;

        [SerializeField] TextMeshProUGUI interactionText;

        [SerializeField] float interactionDistance = 5f;
        [SerializeField] LayerMask interactablesMask;

        Transform lookingAt;
        Transform lookedAt = null;
        Highlight highlight;

        IInteractable currentInteractable;

        private void Start()
        {
            highlight = gameObject.AddComponent<Highlight>();
        }

        public void Update()
        {
            UpdateCurrentInteractable();

            UpdateInteractionText();

            CheckForInteractionInput();

            HighlightInteractable();
        }

        void UpdateCurrentInteractable()
        {
            var ray = playerCamera.ViewportPointToRay(new Vector2(0.5f, 0.5f));

            Physics.Raycast(ray, out var hit, interactionDistance, interactablesMask);

            lookingAt = hit.transform;

            currentInteractable = hit.collider?.GetComponent<IInteractable>();
        }

        void UpdateInteractionText()
        {
            if(currentInteractable == null)
            {
                interactionText.text = string.Empty;
                return;
            }

            interactionText.text = currentInteractable.InteractMessage;
        }

        void CheckForInteractionInput()
        {
            if(Keyboard.current.eKey.wasPressedThisFrame && currentInteractable != null)
            {
                currentInteractable.Interact();
            }
        }

        void HighlightInteractable()
        {
            if(lookedAt != null && lookedAt == null)
            {
                highlight.DisableOutline(lookedAt.gameObject);
                return;
            }
            if(lookingAt != null)
            {
                lookedAt = lookingAt;
                highlight.EnableOutline(lookingAt.gameObject);
            }
        }
    }
}
