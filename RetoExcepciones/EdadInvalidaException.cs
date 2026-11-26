using System;

namespace RetoExcepciones
{
    public class EdadInvalidaException : Exception
    {
        public EdadInvalidaException() : base("La edad debe estar entre 0 y 120 años")
        {
        }

        public EdadInvalidaException(string mensaje) : base(mensaje)
        {
        }

        public EdadInvalidaException(string mensaje, Exception innerException)
            : base(mensaje, innerException)
        {
        }
    }
}