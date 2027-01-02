using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.XR;
using System;
using System.Runtime.InteropServices;
using UnityEngine.UIElements;

public class Button : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler {
    private bool isHovered = false;
    private bool isPressed = false;

    private SpriteRenderer spriteRenderer;
    private Material material;
    //private Color couleurInitiale;
    //private Color couleurSurvol;

    //[SerializeField] private Texture2D defaultCursor;
    //[SerializeField] private Texture2D handCursor;

    [SerializeField] private float scaleTransitionTime = 20;
    private Vector3 defaultScale;
    [SerializeField] private Vector3 hoveredScale = new Vector3(1.15f, 1.15f, 1.15f);
    [SerializeField] private Vector3 pressedScale = new Vector3(0.9f, 0.9f, 0.9f);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        material = spriteRenderer.material;
        //couleurInitiale = spriteRenderer.color;
        //couleurSurvol = Color.gray;

        defaultScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData) {
        isHovered = true;

        //spriteRenderer.color = couleurSurvol;
        //material.SetFloat("_Brightness", 1.5f);
        material.SetFloat("_Opacity", 0.1f);
        //Cursor.SetCursor(handCursor, new Vector2(4, 0), CursorMode.Auto);
        //transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
    }

    public void OnPointerExit(PointerEventData eventData) {
        isHovered = false;

        //spriteRenderer.color = couleurInitiale;
        //material.SetFloat("_Brightness", 1f);
        material.SetFloat("_Opacity", 0f);
        //Cursor.SetCursor(defaultCursor, Vector2.zero, CursorMode.Auto);
        //Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        //transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one, 0.5f * Time.deltaTime);
        //transform.localScale = Vector3.one;
    }

    public void OnPointerDown(PointerEventData eventData) {
        isPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData) {
        isPressed = false;
    }
    void Update() {
        if (isHovered) {
            if (isPressed) {
                transform.localScale = Vector3.Lerp(transform.localScale, pressedScale, scaleTransitionTime * Time.deltaTime);
            } else {
                transform.localScale = Vector3.Lerp(transform.localScale, hoveredScale, scaleTransitionTime * Time.deltaTime);
            }
        } else {
            transform.localScale = Vector3.Lerp(transform.localScale, defaultScale, scaleTransitionTime * Time.deltaTime);
        }
    }
}
