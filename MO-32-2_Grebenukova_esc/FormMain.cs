using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using MO_32_2_Grebenukova_esc.NeuroNet;

namespace MO_32_2_Grebenukova_esc
{
    public partial class FormMain : Form
    {
        private double[] inputPixels; //массив входных данных
        private Network network; // объявление нейросети

        //конструктор
        public FormMain()
        {
            InitializeComponent();

            inputPixels = new double[15];
            network = new Network();
        }

        //обработчик события клика кнопки-пикселя
        private void Changing_State_Pixel_Button_Click(object sender, EventArgs e)
        {
            //если кнопка белая
            if (((Button)sender).BackColor == Color.PowderBlue)
            {
                ((Button)sender).BackColor = Color.Black; //изменение цвета кнопки
                inputPixels[((Button)sender).TabIndex] = 1d; //изменение в массиве
            }
            else //если кнопка черная
            {
                ((Button)sender).BackColor = Color.PowderBlue; //изменение цвета кнопки
                inputPixels[((Button)sender).TabIndex] = 0d;
            }

        }

        private void button_SaveTrainSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "train.txt";
            string tmpStr = numericUpDown_NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n";

            File.AppendAllText(path, tmpStr);
        }

        private void button_SaveTestSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "test.txt";
            string tmpStr = numericUpDown_NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n";

            File.AppendAllText(path, tmpStr);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            //HiddenLayer hiddenLayer1 = new HiddenLayer(5, 7, NeuronType.Hidden, nameof(hiddenLayer1));

            //string path = AppDomain.CurrentDomain.BaseDirectory;
            //double[,] trainset;
            //string[] tmpStr;
            //string[] tmpArrStr = File.ReadAllLines(path + "train.txt"); //считывание обучающей выборки
            //trainset = new double[tmpArrStr.Length, 16]; // определение массива обучающей выборки

            //for (int i = 0; i < tmpArrStr.Length; i++) // перебор строк
            //{
            //    tmpStr = tmpArrStr[i].Split(' '); //разбиение на массив отдельных символов

            //    for (int j = 0; j < 16; j++) //заполнение строки обучающей выборки
            //    {
            //        trainset[i, j] = double.Parse(tmpStr[j]); // преобразование строкового значения
            //    }
            //}
            
            //Shuffling_Array_Rows(trainset);
            //double[,] tmpArr = new double[tmpArrStr.Length, 16];
            //for (int i = 0; i < tmpArrStr.Length; i++)
            //{
            //    for (int j = 0; j < 16; j++)
            //    {
            //        tmpArr[i, j] = trainset[i, j];
            //    }
            //}
        }

        private void buttonRec_Click(object sender, EventArgs e)
        {
            network.ForwardPass(network, inputPixels);
            labelOut.Text = network.Fact.ToList().IndexOf(network.Fact.Max()).ToString();
            labelProbability.Text = (100 * network.Fact.Max()).ToString("0.00") + " %";
        }

        private void button_training_Click(object sender, EventArgs e)
        {
            network.Train(network);

            for(int i = 0; i < network.E_error_avr.Length; i++)
            {
                chartEAVR.Series[0].Points.AddY(network.E_error_avr[i]);
            }

            MessageBox.Show("Обучение успешно завершено", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /*
        public void Shuffling_Array_Rows(double[,] arr)
        {
            Random random = new Random();
            for (int i = arr.GetLength(0) - 1; i > 0; i--)
            {
                int n = random.Next(i + 1);

                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    double tmp = arr[i, j];
                    arr[i, j] = arr[n, j];
                    arr[n, j] = tmp;
                }
            }
        }*/


    }
}