using System;

namespace Reto2_ValidacionEdad
{
    public class EdadInvalidaException : Exception
    {
        public int? EdadIngresada { get; }

        public EdadInvalidaException()
            : base("La edad ingresada no es válida.")
        {
        }

        public EdadInvalidaException(string message)
            : base(message)
        {
        }

        public EdadInvalidaException(string message, Exception innerException)
            : base(message, innerException)
        {
        }

        public EdadInvalidaException(int edadIngresada, string message)
            : base(message)
        {
            EdadIngresada = edadIngresada;
        }
    }

    internal class Program
    {
        private static int LeerYValidarEdad(string entrada)
        {
            int edad = int.Parse(entrada);

            if (edad < 0 || edad > 120)
            {
                throw new EdadInvalidaException(
                    edad,
                    $"La edad {edad} está fuera del rango permitido (0 a 120 años)."
                );
            }

            return edad;
        }

        private static void EjecutarCasoPrueba(string descripcion, string entrada)
        {
            Console.WriteLine($"--- {descripcion} (entrada: '{entrada}') ---");
            try
            {
                int edadValidada = LeerYValidarEdad(entrada);
                Console.WriteLine($"[Éxito] Edad válida registrada: {edadValidada} años.");
            }
            catch (FormatException)
            {
                Console.WriteLine("[Error de formato] Debe ingresar un número entero válido.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("[Error de desbordamiento] El número ingresado es demasiado grande o pequeño para un entero.");
            }
            catch (EdadInvalidaException ex) when (ex.EdadIngresada.HasValue && ex.EdadIngresada.Value < 0)
            {
                Console.WriteLine($"[Edad negativa] {ex.Message}");
            }
            catch (EdadInvalidaException ex) when (ex.EdadIngresada.HasValue && ex.EdadIngresada.Value > 120)
            {
                Console.WriteLine($"[Edad superior al límite] {ex.Message}");
            }
            catch (EdadInvalidaException ex)
            {
                Console.WriteLine($"[Edad inválida] {ex.Message}");
            }
            finally
            {
                Console.WriteLine("[Finally] Cierre del proceso de validación de edad.\n");
            }
        }

        private static void Main(string[] args)
        {
            Console.WriteLine("=== PRUEBAS RETO 2: Validación de Edad ===\n");

            EjecutarCasoPrueba("Entrada válida (límite inferior)", "0");
            EjecutarCasoPrueba("Entrada válida intermedia", "22");
            EjecutarCasoPrueba("Entrada válida (límite superior)", "120");
            EjecutarCasoPrueba("Entrada no numérica (texto)", "veinticinco");
            EjecutarCasoPrueba("Entrada no numérica (decimal)", "22.5");
            EjecutarCasoPrueba("Entrada fuera de rango (negativa)", "-5");
            EjecutarCasoPrueba("Entrada fuera de rango (mayor a 120)", "150");

            Console.Write("Ingrese una edad para probar interactivamente (o presione Enter para omitir): ");
            string? entradaUsuario = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entradaUsuario))
            {
                EjecutarCasoPrueba("Entrada interactiva por consola", entradaUsuario);
            }
        }
    }
}