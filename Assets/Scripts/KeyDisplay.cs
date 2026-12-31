using UnityEngine;
using UnityEngine.UI;
using ColorUtility = UnityEngine.ColorUtility;

public class Key_Display : MonoBehaviour {
    private Image image; // Utiliser Image à la place de SpriteRenderer quand c'est pour un HUD
    private Color couleurInitiale;
    private Color32 couleurGrisé;

    private Character character;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        image = GetComponent<Image>();
        couleurInitiale = image.color;
        couleurGrisé = new Color32(170, 170, 170, 150);
        character = GameObject.FindGameObjectWithTag("Player").GetComponent<Character>();
    }

    // Update is called once per frame
    void Update() {
        if (!character.cleRecup) image.color = couleurGrisé;
        else image.color = couleurInitiale;

        image.enabled = !character.gagne;
    }
}
