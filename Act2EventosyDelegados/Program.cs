using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Act2EventosyDelegados
{

    public class TemperaturaEventArgs : EventArgs
    {
        public decimal TemperaturaActual { get; }
        public decimal Umbral { get; }

        public TemperaturaEventArgs(decimal actual, decimal umbral)
        {
            TemperaturaActual = actual;
            Umbral = umbral;
        }
    }

    public class ControlTemperatura
    {
        public event EventHandler<TemperaturaEventArgs> TemperaturaAlta;
        private decimal _umbral;

        public ControlTemperatura(decimal umbral)
        {
            _umbral = umbral;
        }

        public void Supervisar(decimal temperatura)
        {
            Console.WriteLine($"\nT° actual: {temperatura}°C. Umbral: {_umbral}°C.");
            if (temperatura > _umbral)
            {
                Console.WriteLine("Temperatura alta");
                TemperaturaAlta?.Invoke(this, new TemperaturaEventArgs(temperatura, _umbral));
            }
        }
    }

    public class ServicioAlerta
    {
        public void EnviarAlerta(object sender, TemperaturaEventArgs e)
        {
            Console.WriteLine($" T° de {e.TemperaturaActual}°C excede el umbral de {e.Umbral}°C.");
        }
    }

    public class ServicioRegistroTemperatura
    {
        public void RegistrarTemperatura(object sender, TemperaturaEventArgs e)
        {
            Console.WriteLine($" Temperatura registrada: {e.TemperaturaActual}°C.");
        }
    


    public static void Main(String[] args)
        {
            var control = new ControlTemperatura(25.0m);
            var alerta = new ServicioAlerta();
            var registro = new ServicioRegistroTemperatura();

            control.TemperaturaAlta += alerta.EnviarAlerta;
            control.TemperaturaAlta += registro.RegistrarTemperatura;

            control.Supervisar(23.5m);
            control.Supervisar(26.1m);
        }


    }

}