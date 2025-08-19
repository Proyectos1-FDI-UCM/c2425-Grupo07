//---------------------------------------------------------
// Cambia la preview de los paneles de los niveles dependiendo de qué nivel se trate
// Liling Chen
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using UnityEngine;
using UnityEngine.EventSystems;
// Añadir aquí el resto de directivas using
using UnityEngine.UI;

/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// </summary>
public class ChangePreview : MonoBehaviour, ISelectHandler, IPointerEnterHandler
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints
    [SerializeField] private Image Preview; //Imagen a cambiar
    [SerializeField] private Sprite[] ImagePreview; //Array para enseñar la imabgen del nivel
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints
    [SerializeField] private int[] _allLevels; //array con los nombres de los niveles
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
    void Awake()
    {
        if (GameManager.HasInstance() && _allLevels.Length > 0)
        {
            SearchNames();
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
    /// Obtiene todos los niveles y se guarda su string en una array
    /// </summary>
    void SearchNames()
    {
        Level[] sceneLevels = new Level[0];
        if (GameManager.Instance != null)
        {
             sceneLevels = GameManager.Instance.GetLevels();
        }

        _allLevels = new int[sceneLevels.Length];

        for (int i = 0; i < sceneLevels.Length; i++)
        {
            _allLevels[i] = sceneLevels[i].GetLevelNum();
        }
    }

    /// <summary>
    /// Se busca la imagen correspondiente del nivel y lo cambia en el panel, es llamado desde el script de Level
    /// </summary>
    /// <param name="level"></param>
    public void SetImagePreview(Level level)
    {
        int i = 0;
        while (i < _allLevels.Length && _allLevels[i] != level.GetLevelNum())
        {
            i++;
        }

        Preview.sprite = ImagePreview[i];
    }
    /// <summary>
    /// Hecho Por Guillermo
    /// Cuando se seleccione el objeto que contiene este script la imagen cambiará a la primera que esté asignada en ImagePreview
    /// </summary>
    public void OnSelect(BaseEventData eventData)
    {
        if (ImagePreview.Length > 0)
        {
            Preview.sprite = ImagePreview[0];
        }
    }
    /// <summary>
    /// Hecho por Guillermo
    /// Cuando se le pase el ratón encima del objeto que contiene este script la imagen cambiará a la primera que esté asignada en ImagePreview
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (ImagePreview.Length > 0)
        {
            Preview.sprite = ImagePreview[0];
        }
    }
    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)
    #endregion

} // class ChangePreview 
// namespace
