//---------------------------------------------------------
// En la escena de LeaderBoards asina el contenido de una clasificación al texto
// Guillermo Isaac Ramos Medina
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using TMPro;
using System;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
// Añadir aquí el resto de directivas using


/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// 
/// Esta clase asigna los valores del LeaderBoardManager para que los datos
/// sean accesibles para el jugador en la escena LeaderBoards
/// </summary>
public class LeaderBoardAssign : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints
    [SerializeField] private List<TextMeshProUGUI> InputScore; // Lista de puntuaciones
    [SerializeField] private List<TextMeshProUGUI> InputChars; // Lista de personajes jugados
    [SerializeField] private List<TextMeshProUGUI> InputName;// Lista de nombres de jugadores
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints
    LeaderBoardManager _leaderManager; // Asigna el leaderBoardManager para cambiar entre tableros
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    // Por defecto están los típicos (Update y Start) pero:
    // - Hay que añadir todos los que sean necesarios
    // - Hay que borrar los que no se usen 

    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// </summary>
    void Start()
    {
        if (FindAnyObjectByType<LeaderBoardManager>() != null)
        {
            _leaderManager = FindAnyObjectByType<LeaderBoardManager>();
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
    /// Asigna a cada texto del UI un nombre, puntuación y personaje
    /// </summary>
    public void AssignBoard(List<string> names, List<string> score, List<string> charact)
    {
        for (int i = 0; i < names.Count; i++)
        {//Tienen todos la misma longitud
            InputName[i].text = names[i];
            InputChars[i].text = charact[i];
            InputScore[i].text = score[i];
        }
        Debug.Log("assigned");
    }
    /// <summary>
    /// Cambia el tablero del nivel 0 al nivel 1 y en la corrutina se esperará a recibir los datos
    /// </summary>
    public void ChangeBoard(int leaderSwitch)
    {
        for (int i = 0; i < InputName.Count; i++)
        {//Tienen todos la misma longitud
            InputName[i].text = "---";
            InputChars[i].text = "---";
            InputScore[i].text = "---";
        }
        _leaderManager.SwitchLevelBoard(leaderSwitch);
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)
    #endregion

} // class LeaderBoardAssign 
// namespace
