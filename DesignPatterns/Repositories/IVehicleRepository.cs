using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Repositories
{
    /// <summary>
    /// Repository Pattern: abstrae el origen de datos detrás de esta interfaz.
    /// Permite intercambiar MyVehiclesRepository (en memoria) por DBVehicleRepository
    /// cuando el equipo de base de datos tenga listo el esquema, sin cambiar el HomeController.
    /// </summary>
    public interface IVehicleRepository
    {
        /// <summary>Retorna todos los vehículos almacenados.</summary>
        ICollection<Vehicle> GetVehicles();

        /// <summary>Agrega un vehículo a la colección.</summary>
        void AddVehicle(Vehicle vehicle);

        /// <summary>Busca un vehículo por su ID (GUID en formato string).</summary>
        Vehicle Find(string id);
    }
}
