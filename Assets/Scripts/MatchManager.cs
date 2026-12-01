using UnityEngine;

public class MatchManager : MonoBehaviour
{

    public enum MatchState
    {
        Intro,          // Presentación de personajes
        Ready,          // Preparación
        Fighting,       // Combate activo
        RoundOver,      // Una ronda ha terminado
        MatchOver,      // Encuentro terminado
        Paused          // Partida pausada
    }
    private float TIME = 100.0f;

    void Start()
    {

    }

    void Update()
    {

    }
}
