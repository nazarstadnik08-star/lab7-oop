using System;
using System.Collections;
using System.Collections.Generic;

namespace LinkedListLibrary
{
    /// <summary>
    /// Вузол односпрямованого списку.
    /// </summary>
    public class Node// Клас для представлення вузла в односпрямованому списку
    {
        public short Data { get; set; }// Дані вузла
        public Node Next { get; set; }// Посилання на наступний вузол

        public Node(short data)// Конструктор для створення нового вузла
        {
            Data = data;// Ініціалізація даних
            Next = null;// Ініціалізація посилання на наступний вузол
        }
    }

    /// <summary>
    /// Реалізація односпрямованого списку 
    /// </summary>
    public class SinglyLinkedList : IEnumerable<short>//СПИСОК
    {
        private Node head;// Посилання на перший вузол списку

        /// <summary>
        /// Додавання в початок.
        /// </summary>
        public void AddFirst(short data)// Метод для додавання нового вузла на початок списку
        {
            Node newNode = new Node(data);// Створення нового вузла з переданими даними
            newNode.Next = head;// Встановлення посилання нового вузла на поточний перший вузол
            head = newNode;// Оновлення посилання на перший вузол, тепер це новий вузол
        }

        /// <summary>
        /// Індексатор.
        /// </summary>
        public short this[int index]// Індексатор для доступу до елементів списку за індексом
        {
            get
            {
                Node current = head;// Починаємо з першого вузла
                for (int i = 0; i < index; i++)// Проходимо по списку до потрібного індексу
                {
                    if (current == null) throw new IndexOutOfRangeException();// Якщо індекс виходить за межі списку, викидаємо виключення
                    current = current.Next;// Переходимо до наступного вузла
                }
                return current.Data;// Повертаємо дані вузла на вказаному індексі
            }
        }

        public double GetAverage()// Метод для обчислення середнього значення елементів списку
        {
            if (head == null) return 0;
            long sum = 0; int count = 0;
            foreach (var item in this) { sum += item; count++; }
            return (double)sum / count;
        }

        public short? FindFirstMultiple(short divisor)// Метод для пошуку першого елемента, кратного заданому числу
        {
            foreach (var item in this) if (item % divisor == 0) return item;
            return null;
        }

        public long ProductSmallerThanAverage()// Метод для обчислення добутку елементів, менших за середнє значення
        {
            double avg = GetAverage();
            long product = 1; bool found = false;
            foreach (var item in this)
                if (item < avg) { product *= item; found = true; }
            return found ? product : 0;
        }

        public SinglyLinkedList GetNewListMultiplesOfThree()// Метод для створення нового списку, що містить лише елементи, кратні 3
        {
            SinglyLinkedList newList = new SinglyLinkedList();// Створення нового порожнього списку
            List<short> temp = new List<short>();// Тимчасовий список для зберігання кратних 3 елементів
            foreach (var item in this)// Проходимо по поточному списку
                if (item % 3 == 0) temp.Add(item);// Якщо елемент кратний 3, додаємо його до тимчасового списку
            
            for (int i = temp.Count - 1; i >= 0; i--)// Додаємо елементи з тимчасового списку до нового списку в зворотному порядку, щоб зберегти порядок елементів
                newList.AddFirst(temp[i]);// Додавання елемента на початок нового списку
            return newList;// Повертаємо новий список, що містить лише елементи, кратні 3
        }

        public void RemoveGreaterNodes()// Метод для видалення елементів, більших за середнє значення
        {
            double avg = GetAverage();// Обчислення середнього значення елементів списку
            while (head != null && head.Data > avg) head = head.Next;// Видалення перших вузлів, якщо вони більші за середнє значення
            Node current = head;// Починаємо з першого вузла після видалення більших за середнє значення
            while (current != null && current.Next != null)// Проходимо по списку, перевіряючи наступний вузол
            {
                if (current.Next.Data > avg) current.Next = current.Next.Next;// Якщо наступний вузол більший за середнє значення, пропускаємо його, встановлюючи посилання на наступний після нього вузол
                else current = current.Next;// Інакше переходимо до наступного вузла
            }
        }

        public IEnumerator<short> GetEnumerator()// Реалізація методу GetEnumerator для підтримки foreach
        {
            Node current = head;// Починаємо з першого вузла
            while (current != null) { yield return current.Data; current = current.Next; }// Повертаємо дані поточного вузла і переходимо до наступного вузла, поки не досягнемо кінця списку
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();// Неузагальнений метод GetEnumerator для підтримки старого інтерфейсу 
    }
}