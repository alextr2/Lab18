using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal class TwoDimArray
    {
        private int[,] data;
        public TwoDimArray(int[,] data) //конструктор, який приймає двовимірний масив цілих чисел
        {
            this.data = data;
        }
        public int upperLeftNumber() //повертає число, що знаходиться у верхньому лівому куті масиву
        {
            return data[0, 0];
        }
        public int downRightNumber() //повертає число, що знаходиться у нижньому правому куті масиву
        {
            return data[data.GetLength(0) - 1, data.GetLength(1) - 1];
        }
        public void Print(ListBox listbox) //виводить всі елементи масиву у ListBox, кожен рядок масиву виводиться на окремому рядку ListBox
        {
            for (int i = 0; i < data.GetLength(0); i++)
            {
                string line = ""; //рядок, який буде містити елементи поточного рядка масиву
                for (int j = 0; j < data.GetLength(1); j++) 
                {
                    line += data[i, j] + " "; //додаємо елемент до рядка, розділяючи їх пробілом
                }
                listbox.Items.Add(line);//додаємо рядок до ListBox
            }
        }
    }
}
