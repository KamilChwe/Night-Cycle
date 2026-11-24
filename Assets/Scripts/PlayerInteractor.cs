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
        Transform highlighted = null;

        // Script References
        Player player;
        Highlight highlight;

        IInteractable currentInteractable;

        private void Start()
        {
            player = GetComponent<Player>();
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
                interactionText.text = string.Empty;
                highlight.DisableOutline(highlighted.gameObject);
                currentInteractable.Interact(player.playerObject);
            }
        }

        void HighlightInteractable()
        {
            if(highlighted != null && lookingAt == null)
            {
                highlight.DisableOutline(highlighted.gameObject);
            }
            if(lookingAt != null)
            {
                highlighted = lookingAt;
                highlight.EnableOutline(lookingAt.gameObject);
            }
        }
    }
}
