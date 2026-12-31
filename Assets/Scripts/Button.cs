using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
    private SpriteRenderer spriteRenderer;
    private Material material;
    //private Color couleurInitiale;
    //private Color couleurSurvol;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        material = spriteRenderer.material;
        //couleurInitiale = spriteRenderer.color;
        //couleurSurvol = Color.gray;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        //spriteRenderer.color = couleurSurvol;
        //material.SetFloat("_Brightness", 1.5f);
        material.SetFloat("_Opacity", 0.1f);
    }

    public void OnPointerExit(PointerEventData eventData) {
        //spriteRenderer.color = couleurInitiale;
        //material.SetFloat("_Brightness", 1f);
        material.SetFloat("_Opacity", 0f);
    }
}
