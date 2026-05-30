
    using UnityEngine;

    public class Selectable : MonoBehaviour, IHoverSelectable
    {
        [SerializeField] private GameObject hoverVisual;
        [SerializeField] private GameObject selectedVisual;

        public Factory FactoryBuilding { get; private set; }

        private bool isHovered;
        private bool isSelected;

        private void Awake()
        {
            FactoryBuilding = GetComponent<Factory>();
        }

        public void SetHovered(bool value)
        {
            isHovered = value;
            RefreshVisuals();
        }

        public void SetSelected(bool value)
        {
            isSelected = value;
            RefreshVisuals();
        }

        private void RefreshVisuals()
        {
            if (hoverVisual != null)
                hoverVisual.SetActive(isHovered && !isSelected);

            if (selectedVisual != null)
                selectedVisual.SetActive(isSelected);
        }
    }