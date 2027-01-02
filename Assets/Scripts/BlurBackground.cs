using UnityEngine;
using ColorUtility = UnityEngine.ColorUtility;

public class BlurBackground : MonoBehaviour {
    private SpriteRenderer spriteRenderer;
    private Color32 opacity100;
    private Color32 opacity0;

    [SerializeField] float transitionSpeed;
    private bool backgroundBlur = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        opacity100 = new Color32(255, 255, 255, 255);
        opacity0 = new Color32(255, 255, 255, 0);
    }

    void OnEnable() {
        Events.Controls.AddListener(setOpacity100);
        Events.Menu.AddListener(setOpacity0);
    }

    void OnDisable() {
        Events.Controls.RemoveListener(setOpacity100);
        Events.Menu.RemoveListener(setOpacity0);
    }

    private void setOpacity100() {
        backgroundBlur = true;
    }
    private void setOpacity0() {
        backgroundBlur = false;
    }

    // Update is called once per frame
    void Update() {
        if (backgroundBlur) {
            spriteRenderer.color = Color32.Lerp( // Transition de couleur
                spriteRenderer.color, // De cette couleur
                opacity100, // À cette couleur
                transitionSpeed * Time.deltaTime // Dans cette durée
            );
        } else {
            spriteRenderer.color = Color32.Lerp( // Transition de couleur
                spriteRenderer.color, // De cette couleur
                opacity0, // À cette couleur
                transitionSpeed * Time.deltaTime // Dans cette durée
            );
        }
    }
}
