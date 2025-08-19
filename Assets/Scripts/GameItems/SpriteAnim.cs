//---------------------------------------------------------
// Breve descripción del contenido del archivo
// Guillermo Ramos Medina
// Clank & Clutch
// Proyectos 1 - Curso 2024-25
//---------------------------------------------------------

using System.Collections;
using UnityEngine;
using UnityEngine.UI;
// Añadir aquí el resto de directivas using


/// <summary>
/// Antes de cada class, descripción de qué es y para qué sirve,
/// usando todas las líneas que sean necesarias.
/// 
/// Esta clase se encargará de reproducir una "animación"
/// Cambiando el sprite de la Imagen o del SpriteRenderer con unos
/// sprites especificados en el SerializeField
/// </summary>
public class SpriteAnim : MonoBehaviour
{
    // ---- ATRIBUTOS DEL INSPECTOR ----
    #region Atributos del Inspector (serialized fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // públicos y de inspector se nombren en formato PascalCase
    // (palabras con primera letra mayúscula, incluida la primera letra)
    // Ejemplo: MaxHealthPoints
    [SerializeField] Sprite[] sprites; // Los sprites de las animaciones 
    [SerializeField] float TiempoEntreAnim; // El delay entre sprites
    #endregion
    
    // ---- ATRIBUTOS PRIVADOS ----
    #region Atributos Privados (private fields)
    // Documentar cada atributo que aparece aquí.
    // El convenio de nombres de Unity recomienda que los atributos
    // privados se nombren en formato _camelCase (comienza con _, 
    // primera palabra en minúsculas y el resto con la 
    // primera letra en mayúsculas)
    // Ejemplo: _maxHealthPoints
    SpriteRenderer _spriteRenderer; // El sprite de la animación
    Image _image; // La imagen de la animación
    int _spriteIndex; // Indica el sprite actual
    bool _enAnim = false; // Indica si se está reproduciendo la animación
    #endregion
    
    // ---- MÉTODOS DE MONOBEHAVIOUR ----
    #region Métodos de MonoBehaviour
    
    // Por defecto están los típicos (Update y Start) pero:
    // - Hay que añadir todos los que sean necesarios
    // - Hay que borrar los que no se usen 
    
    /// <summary>
    /// Start is called on the frame when a script is enabled just before 
    /// any of the Update methods are called the first time.
    /// Recoge el spriteRenderer y la imagen si las contiene
    /// </summary>
    void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _image = GetComponent<Image>();
    }

    /// <summary>
    /// Update is called every frame, if the MonoBehaviour is enabled.
    /// Si ya está la animación reproduciéndose no se vuelve a invocar
    /// Se comprobará que no haya errores de referencia
    /// </summary>
    void Update()
    {
        if (_enAnim == false &&  sprites.Length>0 && (_spriteRenderer != null || _image!= null))
        {
            StartCoroutine(Anim());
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

    #endregion
    
    // ---- MÉTODOS PRIVADOS ----
    #region Métodos Privados
    // Documentar cada método que aparece aquí
    // El convenio de nombres de Unity recomienda que estos métodos
    // se nombren en formato PascalCase (palabras con primera letra
    // mayúscula, incluida la primera letra)
    /// <summary>
    /// Se encargará de cambiar a la siguiente imagen con el delay seleccionado en el SerializeField
    /// Se indica que la animación se está reproduciendo
    /// </summary>
    IEnumerator Anim()
    {
        _enAnim = true;
        yield return new WaitForSeconds(TiempoEntreAnim);
        if (_image == null)
        {
            _spriteRenderer.sprite = sprites[_spriteIndex];
        }
        else
        {
            _image.sprite = sprites[_spriteIndex];
        }
        _spriteIndex++;
        if (_spriteIndex >= sprites.Length)
        {
            _spriteIndex = 0;
        }
        _enAnim = false;
    }
    #endregion   

} // class SpriteAnim 
// namespace
