using DesignPatterns.ModelBuilders;
using DesignPatterns.Models;

namespace DesignPatterns.Factories
{
    /// <summary>
    /// Factory concreto para crear un Ford Escape - nuevo modelo solicitado por el Arquitecto.
    /// Agregar modelos futuros solo requiere crear una nueva clase que implemente IVehicleFactory.
    /// </summary>
    public class EscapeFactory : IVehicleFactory
    {
        public Vehicle CreateVehicle()
        {
            return new CarBuilder()
                .setColor("red")
                .setBrand("Ford")
                .setModel("Escape")
                .Build();
        }
    }
}
