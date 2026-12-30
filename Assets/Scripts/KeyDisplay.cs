using Unity.Multiplayer.Center.Common;
using UnityEngine;
using UnityEngine.UI;

public class Key_Display : MonoBehaviour {
    [SerializeField] private bool displayCondition; // true : s'affiche si le joueur a la clé | false : s'affiche si le joueur n'a pas la clé

    //private GameObject gm;
    private Image image;
    private Character character;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        //gm = gameObject;
        image = GetComponent<Image>();
        character = GameObject.FindGameObjectWithTag("Player").GetComponent<Character>();
    }

    // Update is called once per frame
    void Update() {
        //if ((displayCondition && character.cleRecup) || (!displayCondition && !character.cleRecup)) gm.SetActive(true);
        /*if (displayCondition == character.cleRecup) gm.SetActive(true);
        else gm.SetActive(false);*/
        image.enabled = (displayCondition == character.cleRecup && !character.gagne);
    }
}
