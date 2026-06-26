using DesignPatterns.Models;

namespace DesignPatterns.Factories
{
    /// <summary>
    /// Factory Method Pattern: interfaz que define el contrato para crear vehículos.
    /// Permite introducir nuevos modelos sin modificar el código cliente (HomeController).
    /// </summary>
    public interface IVehicleFactory
    {
        Vehicle CreateVehicle();
    }
}
