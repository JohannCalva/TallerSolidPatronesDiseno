using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.Factories
{
    /// <summary>
    /// Factory concreto para crear un Ford Mustang con configuración por defecto.
    /// Usa CarBuilder para asignar propiedades predeterminadas.
    /// </summary>
    public class MustangFactory : IVehicleFactory
    {
        public Vehicle CreateVehicle()
        {
            return new CarBuilder()
                .setColor("red")
                .setBrand("Ford")
                .setModel("Mustang")
                .Build();
        }
    }
}
