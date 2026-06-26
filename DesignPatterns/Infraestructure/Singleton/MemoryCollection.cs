using DesignPatterns.Models;
using DesignPatterns.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;

namespace DesignPatterns.Infraestructure.Singleton
{
    /// <summary>
    /// Singleton Pattern: garantiza una única instancia de la colección en memoria durante
    /// todo el ciclo de vida de la aplicación. Resuelve la pérdida de estado entre requests
    /// que ocurría cuando el repositorio era Transient y creaba una lista vacía por petición.
    /// </summary>
    public class MemoryCollection
    {
        /// <summary>Colección compartida de vehículos accesible por todos los repositorios.</summary>
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();

        // Campo estático que almacena la única instancia
        private static MemoryCollection _instance;

        // Constructor privado: impide instanciación directa desde fuera de la clase
        private MemoryCollection() { }

        /// <summary>
        /// Punto de acceso global a la instancia única. La crea si aún no existe.
        /// </summary>
        public static MemoryCollection Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new MemoryCollection();
                }
                return _instance;
            }
        }
    }
}