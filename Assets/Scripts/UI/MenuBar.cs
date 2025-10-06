using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuBar : MonoBehaviour
{
    // Links to the buttons in the menu bar
    [SerializeField] private Button Home;
    [SerializeField] private Button History;
    [SerializeField] private Button Profile;
    [SerializeField] private Button Settings;
    [SerializeField] private Button Sensors;
    
    // Hot button (currently active)
    [SerializeField] private Button activeButton;

    void Start()
    {
        Home.onClick.AddListener(() => LoadScene("SceneHome"));
        History.onClick.AddListener(() => LoadScene("SceneHistory"));
        Profile.onClick.AddListener(() => LoadScene("SceneProfile"));
        Settings.onClick.AddListener(() => LoadScene("SceneMenu"));
        Sensors.onClick.AddListener(() => LoadScene("SampleScene"));
        
        SetActiveButton(activeButton);
    }

    void LoadScene(string sceneName)
    {
        /*
        SetActiveButton(sceneName switch
        {
            "SceneHome" => Home,
            "SceneHistory" => History,
            "SceneProfile" => Profile,
            "SceneSettings" => Settings,
            "SampleScene" => Sensors,
            //_ => activeButton
        });
        */
        SceneManager.LoadScene(sceneName);
    }

    void SetActiveButton(Button button)
    {
        activeButton.image.color = new Color(1f,1f,1f,1f);
        
        TMP_Text tmp = button.GetComponentInChildren<TMP_Text>();
        if (tmp != null)
        {
            //tmp.fontStyle = FontStyles.Bold;
            var newColour = tmp.color;
            newColour.a = 1f;
            tmp.color = newColour;
        }

        /*
        float activeAlpha = 1f;
        float inactiveAlpha = 0.25f;

        Home.image.color = new Color(Home.image.color.r, Home.image.color.g, Home.image.color.b, button == Home ? activeAlpha : inactiveAlpha);
        History.image.color = new Color(History.image.color.r, History.image.color.g, History.image.color.b, button == History ? activeAlpha : inactiveAlpha);
        Profile.image.color = new Color(Profile.image.color.r, Profile.image.color.g, Profile.image.color.b, button == Profile ? activeAlpha : inactiveAlpha);
        Settings.image.color = new Color(Settings.image.color.r, Settings.image.color.g, Settings.image.color.b, button == Settings ? activeAlpha : inactiveAlpha);
        Sensors.image.color = new Color(Sensors.image.color.r, Sensors.image.color.g, Sensors.image.color.b, button == Sensors ? activeAlpha : inactiveAlpha);
        */
    }
}
