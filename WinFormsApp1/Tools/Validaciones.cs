using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using WinFormsApp1.Domain;

namespace WinFormsApp1.Tools
{
    internal class Validaciones
    {


        internal static class Validador
        {
            public const int DocumentoMinCaracteres = 6;
            public const int DocumentoMaxCaracteres = 10;


            private static readonly Regex PatronCarro = new(@"^[A-Z]{3}\d{3}$", RegexOptions.Compiled);

            private static readonly Regex PatronMoto = new(@"^[A-Z]{3}\d{2}[A-Z]?$", RegexOptions.Compiled);



            public static string NormalizarPlaca(string? placa)
            {
                if (string.IsNullOrWhiteSpace(placa)) return string.Empty;
                return placa.Replace(" ", "").Replace("-", "").Trim().ToUpperInvariant();
            }

            public static bool ValidarDocumento(string? texto, out long documento, out string error)
            {
                documento = 0;
                error = string.Empty;

                string valor = (texto ?? string.Empty).Trim();

                if (valor.Length == 0)
                {
                    error = "La cédula es obligatoria";
                    return false;
                }

                foreach (char c in valor)
                {
                    if (!char.IsDigit(c))
                    {
                        error = "La cédula solo puede contener números";
                        return false;
                    }
                }

                if (valor.Length < DocumentoMinCaracteres || valor.Length > DocumentoMaxCaracteres)
                {
                    error = $"La cédula debe tener entre {DocumentoMinCaracteres} y {DocumentoMaxCaracteres} dígitos " +
                            $"(ingresaste {valor.Length})";
                    return false;
                }

                if (!long.TryParse(valor, out documento) || documento <= 0)
                {
                    error = "La cédula no es válida";
                    return false;
                }

                return true;
            }


            public static bool ValidarPlaca(string? placa, Vehiculo.TipoVehiculo tipo,
                                            out string placaNormalizada, out string error)
            {
                error = string.Empty;
                placaNormalizada = NormalizarPlaca(placa);

                if (placaNormalizada.Length == 0)
                {
                    error = "La placa es obligatoria";
                    return false;
                }

                switch (tipo)
                {
                    case Vehiculo.TipoVehiculo.Carro:
                        if (PatronCarro.IsMatch(placaNormalizada)) return true;

                        error = PatronMoto.IsMatch(placaNormalizada)
                            ? "Esa placa es de una moto, no de un carro.\nUna placa de carro es 3 letras + 3 números (ej: ABC123)"
                            : "Placa de carro inválida.\nDebe ser 3 letras + 3 números (ej: ABC123)";
                        return false;

                    case Vehiculo.TipoVehiculo.Moto:
                        if (PatronMoto.IsMatch(placaNormalizada)) return true;

                        error = PatronCarro.IsMatch(placaNormalizada)
                            ? "Esa placa es de un carro, no de una moto.\nUna placa de moto es 3 letras + 2 números + 1 letra (ej: ABC12D)"
                            : "Placa de moto inválida.\nDebe ser 3 letras + 2 números + 1 letra (ej: ABC12D)";
                        return false;

                    default:
                        error = "Selecciona el tipo de vehículo";
                        return false;
                }
            }
        }
    }
}
