using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Events {
    // Initialisation des events
    public static UnityEvent Play = new UnityEvent();
    public static UnityEvent Menu = new UnityEvent();
    public static UnityEvent Controls = new UnityEvent();

    // Faire s'abonner les fonctions globales aux events
    static Events() {
        Play.AddListener(SetGameScene);
        Menu.AddListener(SetMenuScene);
    }

    // Fonctions globales exécutées par les events
    static void SetGameScene() {
        SceneManager.LoadScene("Game");
        GlobalVariables.inMenu = false;
    }
    static void SetMenuScene() {
        if (!GlobalVariables.inMenu) {
            SceneManager.LoadScene("Menu");
            GlobalVariables.inMenu = true;
        }
    }
}
