using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaCircular
{
    public class ColaCircularInt
    {
        private readonly int[] _items;
        private readonly int _maxSize;
        private int _front;      // Puntero de salida (libera espacio)
        private int _rear;       // Puntero de entrada (ocupa el espacio libre)
        private int _currentSize;

        public ColaCircularInt(int maxSize)
        {
            if (maxSize <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxSize), "El tamaño debe ser positivo.");
            }

            _maxSize = maxSize;
            _items = new int[_maxSize];
            _front = -1;
            _rear = -1;
            _currentSize = 0;
        }

        public bool IsFull() => _currentSize == _maxSize;
        public bool IsEmpty() => _currentSize == 0;

        public void Enqueue(int item)
        {
            if (IsFull())
            {
                throw new InvalidOperationException("Cola llena. No se puede encolar.");
            }

            if (IsEmpty())
            {
                _front = 0;
            }

            // CÁLCULO CIRCULAR: Garantiza que _rear avance, y al llegar al final del arreglo, 
            // regrese al índice 0 para REUTILIZAR el primer espacio liberado por _front.
            _rear = (_rear + 1) % _maxSize;

            // El nuevo dato se guarda en el espacio que acaba de ser señalado por _rear.
            _items[_rear] = item;
            _currentSize++;
        }

        public int Dequeue()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Cola vacía. No se puede desencolar.");
            }

            int item = _items[_front];

            // ¡Importante para la visualización "vacio"! Se limpia el espacio liberado.
            _items[_front] = default(int);

            // El puntero _front avanza de forma circular, liberando el siguiente espacio.
            _front = (_front + 1) % _maxSize;
            _currentSize--;

            if (IsEmpty())
            {
                _front = -1;
                _rear = -1;
            }

            return item;
        }

        public int Peek()
        {
            if (IsEmpty())
            {
                throw new InvalidOperationException("Cola vacía.");
            }
            return _items[_front];
        }

        public int[] GetInternalArray()
        {
            return _items;
        }
    }
}

