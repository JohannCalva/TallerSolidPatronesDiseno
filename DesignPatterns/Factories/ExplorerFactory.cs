using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.Factories
{
    /// <summary>
    /// Factory concreto para crear un Ford Explorer con configuración por defecto.
    /// Usa CarBuilder para asignar propiedades predeterminadas.
    /// </summary>
    public class ExplorerFactory : IVehicleFactory
    {
        public Vehicle CreateVehicle()
        {
            return new CarBuilder()
                .setColor("red")
                .setBrand("Ford")
                .setModel("Explorer")
                .Build();
        }
    }
}
