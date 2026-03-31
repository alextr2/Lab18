using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal class Onedigit
    {
        private int[] data;

        public Onedigit(int[] data) //конструктор, який приймає одновимірний масив цілих чисел
        {
            this.data = data;
        }
        public int PositiveSum()  //повертає суму всіх додатних чисел у масиві
        {
            int sum = 0;
            foreach (int i in data)
            {
                if (i > 0)
                {
                    sum += i;
                }
            }
            return sum;
        }
        public int SumBeforeMin() //повертає суму всіх чисел, що знаходяться у масиві перед мінімальним числом
        {
            int min = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] < data[min])
                {
                    min = i;
                }
            }
            int result = 0;
            for (int i = 0; i < min; i++)
            {
                result += data[i];
            }
            return result;
        }
        public int[] SortEvenOdds()
        { //повертає новий масив, у якому всі парні числа з початкового масиву розташовані на початку, а всі непарні числа - в кінці.
          //При цьому парні та непарні числа повинні бути відсортовані за зростанням.
            int[] even = new int[data.Length];
            int[] odd = new int[data.Length];
            int evenIndex = 0;
            int oddIndex = 0;
            for (int i = 0; i < data.Length; i++)
            {
                if (data[i] % 2 == 0)
                {
                    even[evenIndex] = data[i];
                    evenIndex++;
                }
                else
                {
                    odd[oddIndex] = data[i];
                    oddIndex++;
                }
            }
            Array.Sort(even, 0, evenIndex); //сортуємо парні числа за зростанням
            Array.Sort(odd, 0, oddIndex); //сортуємо непарні числа за зростанням
            int[] result = new int[data.Length]; //створюємо новий масив для результату
            Array.Copy(even, 0, result, 0, evenIndex); //копіюємо відсортовані парні числа на початок результату
            Array.Copy(odd, 0, result, evenIndex, oddIndex);  //копіюємо відсортовані непарні числа в кінець результату, починаючи з індексу, що дорівнює кількості парних чисел
            return result; //повертаємо відсортований масив
        }
    }
}
