using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        Onedigit onedigit; //змінна для зберігання одновимірного масиву
        TwoDimArray twoDimArray; //змінна для зберігання двовимірного масиву
        public Form1()
        {
            InitializeComponent();
        }

        private void ImportTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9'))  //дозволяємо вводити лише цифри
            {
                return;
            }
            if (e.KeyChar == ',') //дозволяємо вводити кому для розділення чисел
            {
                return;
            }
            if (e.KeyChar == '-') //дозволяємо вводити мінус для від'ємних чисел
            {     
                return; 
            }
            if (char.IsControl(e.KeyChar)) //дозволяємо використовувати клавіші керування
            {
                if (e.KeyChar == (char)Keys.Enter)
                { 
                    CreateButton.Focus();  //переходимо до кнопки створення масиву при натисканні Enter
                }
                return;
            }
            e.Handled = true;
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            if (ImportTextBox.Text == "")  //перевіряємо, чи не порожній текстовий бокс
            {
                MessageBox.Show("Please enter some numbers.");
                return;
            }
            string[] input = ImportTextBox.Text.Split(','); //розділяємо введений текст на окремі числа за допомогою коми
            int[] result = new int[input.Length]; //створюємо масив для зберігання чисел
            for (int i = 0; i < input.Length; i++) 
            {
                int value;
                if (!int.TryParse(input[i].Trim(), out value)) //намагаємося перетворити кожен елемент на ціле число, якщо не вдається - присвоюємо 0
                {
                    value = 0;
                }
                result[i] = value;
            }
            onedigit = new Onedigit(result); //створюємо об'єкт класу Onedigit з отриманим масивом
            MessageBox.Show("Array created successfully.");
        }

        private void PositiveSum_Click(object sender, EventArgs e)
        {
            if (onedigit == null) //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create an array first.");
                return;
            }
            ResultBox.Items.Add("Сума додатніх чисел: " + onedigit.PositiveSum());
        }

        private void SumBeforeMinButton_Click(object sender, EventArgs e)
        {
            if (onedigit == null) //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create an array first.");
                return;
            }
            ResultBox.Items.Add("Сума чисел до мінімального: " + onedigit.SumBeforeMin());
        }

        private void SortButton_Click(object sender, EventArgs e)
        {
            if (onedigit == null) //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create an array first.");
                return;
            }
            int[] sorted = onedigit.SortEvenOdds(); //отримуємо відсортований масив, де спочатку йдуть парні числа, а потім непарні
            ResultBox.Items.Add("Відсортовані числа(спочатку парні, потім непарні) " + string.Join(", ", sorted));
        }

        private void FirstRowTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) //дозволяємо вводити лише цифри
            {
                return;
            }
            if (e.KeyChar == ',') //дозволяємо вводити кому для розділення чисел
            {
                return;
            }
            if (e.KeyChar == '-') //дозволяємо вводити мінус для від'ємних чисел
            {
                return;
            }
            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    SecondRowTextBox.Focus(); //переходимо до другого рядка при натисканні Enter
                }
                return;
            }
            e.Handled = true;
        }

        private void SecondRowTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) //дозволяємо вводити лише цифри
            {
                return;
            }
            if (e.KeyChar == ',') //дозволяємо вводити кому для розділення чисел
            {
                return;
            }
            if (e.KeyChar == '-') //дозволяємо вводити мінус для від'ємних чисел
            {
                return;
            }
            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    ThirdRowTextBox.Focus(); //переходимо до третього рядка при натисканні Enter
                }
                return;
            }
            e.Handled = true;
        }

        private void ThirdRowTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= '0') && (e.KeyChar <= '9')) //дозволяємо вводити лише цифри
            {
                return;
            }
            if (e.KeyChar == ',') //дозволяємо вводити кому для розділення чисел
            {
                return;
            }
            if (e.KeyChar == '-')  // дозволяємо вводити мінус для від'ємних чисел
            {
                return;
            }
            if (char.IsControl(e.KeyChar))
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    DisplayButton.Focus(); //переходимо до кнопки відображення масиву при натисканні Enter
                }
                return;
            }
            e.Handled = true;
        }

        private void DisplayButton_Click(object sender, EventArgs e)
        {
          if(twoDimArray == null) //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create a array first.");
                return;
            } 
          twoDimArray.Print(DisplayListBox); //виводимо всі елементи двовимірного масиву у ListBox, кожен рядок масиву виводиться на окремому рядку ListBox
        }

        private void CreateArrayButton_Click(object sender, EventArgs e)
        { 
            if (FirstRowTextBox.Text == "" || SecondRowTextBox.Text == "" || ThirdRowTextBox.Text == "") //перевіряємо, чи не порожні текстові бокси для трьох рядків
            {
                MessageBox.Show("Please fill in all three rows.");
                return;
            }
            string[] firstRow = FirstRowTextBox.Text.Split(',');
            string[] secondRow = SecondRowTextBox.Text.Split(',');
            string[] thirdRow = ThirdRowTextBox.Text.Split(',');
            //створюємо двовимірний масив, де кількість стовпців визначається мінімальною кількістю елементів серед трьох рядків, щоб уникнути виходу за межі масиву
            int[,] data = new int[3, Math.Min(firstRow.Length, Math.Min(secondRow.Length, thirdRow.Length))];
            for (int i = 0; i < data.GetLength(1); i++)  
            {
                if (int.TryParse(firstRow[i].Trim(), out int value)) //намагаємося перетворити кожен елемент першого рядка на ціле число, якщо не вдається - присвоюємо 0
                {
                    data[0, i] = value;
                }
                else
                {
                    data[0, i] = 0;
                }
            }
            for (int i = 0; i < data.GetLength(1); i++)
            {
                if (int.TryParse(secondRow[i].Trim(), out int value)) //намагаємося перетворити кожен елемент другого рядка на ціле число, якщо не вдається - присвоюємо 0
                {
                    data[1, i] = value;
                }
                else
                {
                    data[0, i] = 0;
                }
            }
            for (int i = 0; i < data.GetLength(1); i++)
            {
                if (int.TryParse(thirdRow[i].Trim(), out int value)) //намагаємося перетворити кожен елемент третього рядка на ціле число, якщо не вдається - присвоюємо 0
                {
                    data[2, i] = value;
                }
                else
                {
                    data[0, i] = 0;
                }
            }
            twoDimArray = new TwoDimArray(data); //створюємо об'єкт класу TwoDimArray з отриманим двовимірним масивом
        }

        private void FirstNumber_Click(object sender, EventArgs e)
        {
            if (twoDimArray == null)  //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create a array first.");
                return;
            }
            DisplayListBox.Items.Add("Перший елемент: " + twoDimArray.upperLeftNumber());  //виводимо число, що знаходиться у верхньому лівому куті масиву
        }

        private void LastNumber_Click(object sender, EventArgs e)
        {
            if(twoDimArray == null) //перевіряємо, чи створений масив перед виконанням операції
            {
                MessageBox.Show("Please create a array first.");
                return;
            }
            DisplayListBox.Items.Add("Останній елемент: " + twoDimArray.downRightNumber()); //виводимо число, що знаходиться у нижньому правому куті масиву
        }
    }
}
