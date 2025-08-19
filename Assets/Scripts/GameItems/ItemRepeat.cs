//---------------------------------------------------------
// Repite una imagen a la mitad para dar un efecto parallax
// Guillermo Ramos Medina
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using UnityEngine;
// Añadir aquí el resto de directivas using


/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// 
/// Se encarga de coger el tamaño del BoxCollider2D para calcular la mitad y 
/// repetir el objeto cuando se llega a esa mitad
/// </summary>
public class ItemRepeat : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints

    // Mueve Izquierda
    [SerializeField] float VelMove = 20;
    [SerializeField] int Dir; //0 en X, 1 en Y
    #endregion

    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints
    //Repite Fondo
    private Vector3 _pos;
    private RectTransform _rectTransform;
    //Po = Posición origen
    float _anchoRep;
    #endregion

    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour

    // Por defecto están los típicos (Update y Start) pero:
    // - Hay que añadir todos los que sean necesarios
    // - Hay que borrar los que no se usen 

    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// Se recoge el ancho del boxCollider, el recTransform si lo tiene, si no
    /// se recoge su posición del Transform
    /// </summary>
    void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        if ( _rectTransform == null )
        {
            _pos = transform.position;
        }
        else
        {
            _pos = _rectTransform.position;
        }
        _anchoRep = GetComponent<BoxCollider2D>().size.x / 2;
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// Si la imagen llega a la mitad se reiniciará su posición para dar efecto parallax
    /// </summary>
    void Update()
    {
        if ((transform.position.x > _pos.x + _anchoRep && Dir == 0 || transform.position.y > _pos.y + _anchoRep && Dir == 1) && _rectTransform == null ||
            _rectTransform.position.x > _pos.x+_anchoRep && Dir == 0 || _rectTransform.position.y > _pos.y + _anchoRep && Dir == 1)
        {
            if (_rectTransform != null)
            {
                _rectTransform.position = _pos;
            }
            else
            {
                transform.position = _pos;
            }
        }
        transform.Translate(Vector3.left * Time.deltaTime * VelMove);
    }
    #endregion

    // ---- MÉTODOS PÚBLICOS ----
    #region Métodos públicos
    // Documentar cada método que aparece aquí con ///<summary>
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)
    // Ejemplo: GetPlayerController

    #endregion

    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)

    #endregion

} // class ItemRepeat 
// namespace
