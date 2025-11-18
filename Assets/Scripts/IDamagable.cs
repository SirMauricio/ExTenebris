// EN IDamagable.cs

using UnityEngine;

// Definición de la interfaz
public interface IDamagable
{
    /// <summary>
    /// Función de contrato que debe ser implementada por cualquier objeto que pueda recibir daño.
    /// </summary>
    /// <param name="cantidadDano">La cantidad de daño a aplicar.</param>
    void RecibirDano(int cantidadDano);
}