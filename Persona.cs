using System;

namespace CalculadoraIMC
{
    // Clase Persona con los atributos requeridos
    public class Persona
    {
        // Atributos principales (requeridos)
        public string Nombre { get; set; }
        public double Peso { get; set; } // en kg
        public double Altura { get; set; } // en metros
        
        // 5 atributos adicionales
        public int Edad { get; set; }
        public string Genero { get; set; }
        public string Ciudad { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        // Constructor
        public Persona(string nombre, double peso, double altura, int edad, 
                      string genero, string ciudad, string telefono, string email)
        {
            Nombre = nombre;
            Peso = peso;
            Altura = altura;
            Edad = edad;
            Genero = genero;
            Ciudad = ciudad;
            Telefono = telefono;
            Email = email;
        }

        // Método para calcular el IMC
        public double CalcularIMC()
        {
            if (Altura <= 0)
            {
                throw new ArgumentException("La altura debe ser mayor a cero.");
            }
            
            return Peso / (Altura * Altura);
        }

        // Método para clasificar el IMC según los rangos de la OMS
        public void ClasificarIMC()
        {
            double imc = CalcularIMC();
            string composicionCorporal;
            string riesgoAsociado;

            if (imc < 18.5)
            {
                composicionCorporal = "Bajo peso";
                riesgoAsociado = "Riesgo de deficiencias nutricionales, anemia y osteoporosis.";
            }
            else if (imc >= 18.5 && imc <= 24.9)
            {
                composicionCorporal = "Normal";
                riesgoAsociado = "Riesgo bajo; estado saludable.";
            }
            else if (imc >= 25 && imc <= 29.9)
            {
                composicionCorporal = "Sobrepeso";
                riesgoAsociado = "Riesgo aumentado de enfermedades cardiovasculares, hipertensión y diabetes.";
            }
            else if (imc >= 30 && imc <= 34.9)
            {
                composicionCorporal = "Obesidad Tipo I (moderada)";
                riesgoAsociado = "Riesgo alto de diabetes tipo 2, hipertensión y problemas cardiovasculares.";
            }
            else if (imc >= 35 && imc <= 39.9)
            {
                composicionCorporal = "Obesidad Tipo II (severa)";
                riesgoAsociado = "Riesgo muy alto de complicaciones graves: infartos, apnea del sueño, artrosis.";
            }
            else
            {
                composicionCorporal = "Obesidad Tipo III (mórbida)";
                riesgoAsociado = "Riesgo extremadamente alto: enfermedades cardiovasculares, metabólicas y mayor mortalidad.";
            }

            // Mostrar resultados
            Console.WriteLine("\n=== RESULTADOS DEL ANÁLISIS DE IMC ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad} años");
            Console.WriteLine($"Género: {Genero}");
            Console.WriteLine($"Peso: {Peso} kg");
            Console.WriteLine($"Altura: {Altura} m");
            Console.WriteLine($"\nIMC calculado: {imc:F2}");
            Console.WriteLine($"Composición corporal: {composicionCorporal}");
            Console.WriteLine($"Riesgo asociado: {riesgoAsociado}");
        }

        // Método adicional para mostrar información de la persona
        public void MostrarInformacion()
        {
            Console.WriteLine("\n=== INFORMACIÓN DE LA PERSONA ===");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Edad: {Edad} años");
            Console.WriteLine($"Género: {Genero}");
            Console.WriteLine($"Ciudad: {Ciudad}");
            Console.WriteLine($"Teléfono: {Telefono}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Peso: {Peso} kg");
            Console.WriteLine($"Altura: {Altura} m");
        }
    }
}