//---------------------------------------------------------
// Se encargará de asignar la puntuación a cada jugador
// Guillermo Isaac Ramos Medina
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using Dan.Main;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
// Añadir aquí el resto de directivas using


/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// 
/// Esta clase se encarga de añadir elementos a la lista de puntuación, si se pulsa un botón se invocará
/// a submitScore, enviando los datos al LeaderBoardManager
/// </summary>
public class LeaderScore : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints
    [SerializeField] private TextMeshProUGUI InputScore; // Puntuación obtenida
    [SerializeField] private TMP_InputField InputName; // Nombre enviado
    [SerializeField] private LeaderBoardManager LeaderManager; // Tabla de puntuación

    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints
    string[] TotalPlayers; // Total de jugadores en el nivel
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    // Por defecto están los típicos (Update y Start) pero:
    // - Hay que añadir todos los que sean necesarios
    // - Hay que borrar los que no se usen 

    /// <summary>
    /// Se busca al LeaderBoardManager para añadir la puntuación y al levelManager para saber el número de jugadores
    /// </summary>
    void Awake()
    {
        LeaderManager = FindAnyObjectByType<LeaderBoardManager>();
        if (FindAnyObjectByType<LevelManager>()!=null)
        {
            TotalPlayers = FindAnyObjectByType<LevelManager>().ReturnPlayers();
        }
    }
    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)
    // Ejemplo: GetPlayerController
    
    /// <summary>
    /// Añade la puntuación obtenida al tablero de puntuación con su Nombre, puntuación y personaje
    /// </summary>
    public void SubmitScore(int level)
    {
        LeaderManager.SwitchLevelBoard(level);
        string Players = "";
        for (int i = 0; i < TotalPlayers.Length; i++)
        {
            Players += TotalPlayers[i]+" ";
        }
        LeaderManager.SetLeaderBoardEntry(InputName.text, int.Parse(InputScore.text), Players);
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)

    #endregion

} // class LeaderScore 
// namespace
