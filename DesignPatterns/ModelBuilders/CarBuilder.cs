using DesignPatterns.Models;
using System;

namespace DesignPatterns.ModelBuilders
{
    /// <summary>
    /// Builder Pattern: construye objetos Car con propiedades configurables y valores por defecto.
    /// Facilita agregar nuevas propiedades en futuros sprints sin cambiar el constructor de Car.
    /// </summary>
    public class CarBuilder
    {
        private string color = "red";
        private string brand = "Ford";
        private string model = "Mustang";
        // Año actual como propiedad por defecto (requerimiento del equipo de negocio)
        private int year = DateTime.Now.Year;

        public CarBuilder setColor(string color)
        {
            this.color = color;
            return this;
        }

        public CarBuilder setBrand(string brand)
        {
            this.brand = brand;
            return this;
        }

        public CarBuilder setModel(string model)
        {
            this.model = model;
            return this;
        }

        public CarBuilder setYear(int year)
        {
            this.year = year;
            return this;
        }

        public Vehicle Build()
        {
            // Corrección: el constructor de Car es (color, brand, model)
            var car = new Car(color, brand, model);
            car.Year = year;
            return car;
        }
    }
}
