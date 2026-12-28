using UnityEngine;

public class ExitDoor : MonoBehaviour {
    public Sprite openedSprite;
    public Sprite closedSprite;
    private SpriteRenderer spriteRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        spriteRenderer = GetComponent<SpriteRenderer>();
        //openedSprite = Resources.Load<Sprite>("Sprites/Opened Exit Door");
        //closedSprite = Resources.Load<Sprite>("Sprites/Closed Exit Door");

        setSprite(closedSprite);
    }

    public void setSprite(Sprite sprite) {
        spriteRenderer.sprite = sprite;
    }
}
