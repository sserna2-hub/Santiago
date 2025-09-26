using System;

namespace CalculadoraIMC
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== CALCULADORA DE ÍNDICE DE MASA CORPORAL (IMC) ===");
            Console.WriteLine("Por favor, ingrese los siguientes datos:\n");

            try
            {
                // Capturar datos desde la consola
                Console.Write("Nombre: ");
                string nombre = Console.ReadLine();

                Console.Write("Peso (kg): ");
                double peso = Convert.ToDouble(Console.ReadLine());

                Console.Write("Altura (metros): ");
                double altura = Convert.ToDouble(Console.ReadLine());

                Console.Write("Edad: ");
                int edad = Convert.ToInt32(Console.ReadLine());

                Console.Write("Género: ");
                string genero = Console.ReadLine();

                Console.Write("Ciudad: ");
                string ciudad = Console.ReadLine();

                Console.Write("Teléfono: ");
                string telefono = Console.ReadLine();

                Console.Write("Email: ");
                string email = Console.ReadLine();

                // Validar datos básicos
                if (peso <= 0 || altura <= 0)
                {
                    Console.WriteLine("Error: El peso y la altura deben ser valores positivos.");
                    return;
                }

                if (edad <= 0 || edad > 120)
                {
                    Console.WriteLine("Error: La edad debe ser un valor válido (1-120 años).");
                    return;
                }

                // Instanciar objeto Persona
                Persona persona = new Persona(nombre, peso, altura, edad, genero, ciudad, telefono, email);

                // Mostrar información de la persona
                persona.MostrarInformacion();

                // Calcular y clasificar el IMC
                persona.ClasificarIMC();

                // Mostrar recomendación adicional
                MostrarRecomendacion(persona.CalcularIMC());

            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Por favor, ingrese valores numéricos válidos para peso, altura y edad.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Método adicional para mostrar recomendaciones
        static void MostrarRecomendacion(double imc)
        {
            Console.WriteLine("\n=== RECOMENDACIÓN GENERAL ===");
            
            if (imc < 18.5)
            {
                Console.WriteLine("Recomendación: Consulte con un nutricionista para aumentar de peso de forma saludable.");
                Console.WriteLine("Sugerencia: Incremente el consumo de alimentos nutritivos y realice ejercicios de fuerza.");
            }
            else if (imc >= 18.5 && imc <= 24.9)
            {
                Console.WriteLine("Recomendación: ¡Excelente! Mantenga sus hábitos saludables.");
                Console.WriteLine("Sugerencia: Continúe con una dieta balanceada y ejercicio regular.");
            }
            else if (imc >= 25 && imc <= 29.9)
            {
                Console.WriteLine("Recomendación: Considere modificar su dieta y aumentar la actividad física.");
                Console.WriteLine("Sugerencia: Reduzca el consumo de alimentos procesados y realice ejercicio aeróbico.");
            }
            else
            {
                Console.WriteLine("Recomendación: Es importante consultar con un médico y nutricionista.");
                Console.WriteLine("Sugerencia: Siga un plan de alimentación y ejercicio supervisado por profesionales.");
            }
        }
    }
}
