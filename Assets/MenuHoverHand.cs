using UnityEngine;
using UnityEngine.EventSystems;

public class MenuHoverHand : MonoBehaviour,
IPointerEnterHandler, IPointerExitHandler,
ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject pointer;

    private void Start()
    {
        pointer.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData) => pointer.SetActive(true);
    public void OnPointerExit(PointerEventData eventData) => pointer.SetActive(false);

    public void OnSelect(BaseEventData eventData) => pointer.SetActive(true);
    public void OnDeselect(BaseEventData eventData) => pointer.SetActive(false);
}
