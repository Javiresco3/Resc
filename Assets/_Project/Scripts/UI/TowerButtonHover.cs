using UnityEngine;
using UnityEngine.EventSystems;

public class TowerButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private int towerIndex = 0;
    [SerializeField] private BuildHudInfoUI buildHudInfoUI;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (buildHudInfoUI != null)
        {
            buildHudInfoUI.ShowHoverHint(towerIndex);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (buildHudInfoUI != null)
        {
            buildHudInfoUI.ClearHoverHint(towerIndex);
        }
    }
}