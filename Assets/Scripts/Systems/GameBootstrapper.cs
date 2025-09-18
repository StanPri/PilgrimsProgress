using UnityEngine;
using UnityEngine.SceneManagement;

namespace PilgrimsProgress.Systems
{
    public class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private string sceneToLoad = "Slough_FirstAttempt";

        private void Start()
        {
            if (!SceneManager.GetSceneByName(sceneToLoad).isLoaded)
            {
                SceneManager.LoadSceneAsync(sceneToLoad, LoadSceneMode.Single);
            }
        }
    }
}
