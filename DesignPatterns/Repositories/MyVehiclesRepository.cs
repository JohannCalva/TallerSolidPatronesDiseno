using DesignPatterns.Infraestructure.Singleton;
using DesignPatterns.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DesignPatterns.Repositories
{
    /// <summary>
    /// Implementación en memoria de IVehicleRepository usando el Singleton MemoryCollection.
    /// Solución temporal mientras el equipo de BD finaliza el esquema; cuando esté listo
    /// se registra DBVehicleRepository en el DI container sin cambiar este código.
    /// </summary>
    public class MyVehiclesRepository : IVehicleRepository
    {
        // Accede a la instancia única del Singleton — garantiza colección compartida entre requests
        private readonly MemoryCollection _memoryCollection = MemoryCollection.Instance;

        public MyVehiclesRepository()
        {

        }

        public void AddVehicle(Vehicle vehicle)
        {
            _memoryCollection.Vehicles.Add(vehicle);
        }

        public Vehicle Find(string id)
        {
           return  _memoryCollection.Vehicles.FirstOrDefault(v => v.ID.Equals(new Guid(id)));
        }

        public ICollection<Vehicle> GetVehicles()
        {
            return _memoryCollection.Vehicles;
        }

        
    }
}
