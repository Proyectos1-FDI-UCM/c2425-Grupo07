//---------------------------------------------------------
// Este archivo será responsable de la creación y organización de las tablas de puntuación
// Guillermo Ramos Medina
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using Dan.Main;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.Networking;
// Añadir aquí el resto de directivas using

/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// 
/// Esta clase se encarga de Acceder al internet para cargar un tablero de puntuación
/// Además devuelve, nombre, puntuación y personaje para la clasificatoria
/// </summary>
public class LeaderBoardManager : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints
    [SerializeField] private List<string> NamesTxt;

    [SerializeField] private List<string> ScoresTxt;

    [SerializeField] private List<string> CharacterTxt;


    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints

    string[] _badWords = {"Dick", "Nigg", "KKK", "Puta", "Puto",
                          "Cunt", "pene", "fuck", "Cum", "Sex", "C=3","C==3"};
    string[] PublicLeaderBoardKeyP1 = {
        "6eb5fca34ee55184d9dc9eb9d330695c065bce54f480c552a5781cb67eb2d831", //Esta es la del Nivel 1 con 1 jugador
        "6eb5fca34ee55184d9dc9eb9d330695c065bce54f480c552a5781cb67eb2d831" };//Esta es la del Nivel 2 con 1 jugador
    int _nivelLeaderBoard = 0;

    LeaderBoardAssign _leaderAssign;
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
    {//Asumiendo que se empieza desde otra escena que no sea la de LeaderBoards
        SceneManager.activeSceneChanged += ChangedActiveScene;
    }
    private void ChangedActiveScene(Scene current, Scene next)
    {
        string currentName = current.name;

        if (currentName == null)
        {
            // Scene1 has been removed
            currentName = "Replaced";
        }
        if (FindAnyObjectByType<LeaderBoardAssign>() != null)
        {
            _leaderAssign = FindAnyObjectByType<LeaderBoardAssign>();
        }
        GetLeaderBoard();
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
    /// Obtenemos el tablero de puntuación si hay conexión a internet
    /// </summary>
    public void GetLeaderBoard()
    {

        LeaderboardCreator.GetLeaderboard(PublicLeaderBoardKeyP1[_nivelLeaderBoard], ((msg) =>
        {
            int LoopLength = NamesTxt.Count;
            if (msg.Length < NamesTxt.Count)
            {
                LoopLength = msg.Length;
            }
            
            //for (int j = 0; j < LoopLength; j++)
            //{
            //    for (int k = 0; k < LoopLength; k++)
            //    {
            //        if (msg[j].Username == msg[k].Username && j != k)
            //        {
            //            if (msg[j].Score > msg[k].Score)
            //            {
            //                msg[k].Username = "";
            //                msg[k].Score = 0;
            //                msg[k].Extra = "";
            //                //Usar deleteEntry cuanto esté seguro
            //            }
            //        }
            //    }
            //}
            //int noChar = 0;
            //bool Haschange = true;
            // = (msg.Length < NamesTxt.Length) ? msg.Length : NamesTxt.Length;
            for (int i = 0; i < LoopLength; i++)
            {
                //if (msg[i].Username != "")
                //{
                    NamesTxt[i] = msg[i].Username;
                    if (_nivelLeaderBoard == 0)
                    {//Si es 0 tiene formato n0, si no tiene formato minutos, segundos
                        ScoresTxt[i] = msg[i].Score.ToString("n0");
                    }
                    else
                    {
                        ScoresTxt[i] = string.Format("{0:00}:{1:00}", msg[i].Score / 60, msg[i].Score % 60);
                    }
                    string CharacterMsg = msg[i].Extra;
                    if (CharacterMsg.Contains("Rack"))
                    {
                        CharacterMsg = "<color=\"lightblue\"> Rack";
                    }
                    else
                    {
                        CharacterMsg = "<color=\"orange\"> Albert";
                    }
                    CharacterTxt[i] = CharacterMsg;
                    //Haschange = true;
                    //noChar++;
                //}
                //else if (Haschange)
                //{
                //    noChar = i;
                //    Haschange = false;
                //    Debug.Log(i);
                //}
            }
            if (_leaderAssign != null)
            {
                _leaderAssign.AssignBoard(NamesTxt, ScoresTxt, CharacterTxt);
            }
        }
        ));
    }

    /// <summary>
    /// Añade un nuevo jugador acorde a su usuario, puntuación y personaje usado.
    /// </summary>
    public void SetLeaderBoardEntry(string username, int score, string extra)
    {
        LeaderboardCreator.UploadNewEntry(PublicLeaderBoardKeyP1[_nivelLeaderBoard], username, score, extra, ((msg)=>
        {
            // username.Substring(0, 8); // Ya se hace en el inputField
            //if (System.Array.IndexOf(_badWords, name) != -1) return;
            GetLeaderBoard();
        }));
        LeaderboardCreator.ResetPlayer();
    }
    /// <summary>
    /// Vaciaremos la tabla de puntuación para luego meter los valores de la otra tabla
    /// </summary>
    /// <param name="levelToGo"></param>
    public void SwitchLevelBoard(int levelToGo)
    {
        _nivelLeaderBoard = levelToGo;
        for (int i = 0; i < NamesTxt.Count; i++)
        {
            NamesTxt[i] = "";
            ScoresTxt[i] = "";
            CharacterTxt[i] = "";
        }
        GetLeaderBoard();
    }

    public Action<bool> isOnline()
    {
        Action<bool> isOnline = null;
        LeaderboardCreator.Ping(isOnline);
        return isOnline;
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)

    #endregion

} // class LeaderBoards 
// namespace
