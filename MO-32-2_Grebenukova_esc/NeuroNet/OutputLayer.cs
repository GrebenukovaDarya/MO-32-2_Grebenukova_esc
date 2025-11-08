namespace MO_32_2_Grebenukova_esc.NeuroNet
{
    class OutputLayer : Layer
    {
        public OutputLayer(int non, int nopn, NeuronType nt, string nm_Layer) : base(non, nopn, nt, nm_Layer)
        { }

        // прямой проход 
        public override void Recognize(Network net, Layer nextLayer)
        {
            double e_sum = 0;
            for (int i = 0; i < neurons.Length; i++)
            {
                e_sum += neurons[i].Output;
            }
            for (int i = 0; i < neurons.Length; i++)
            {
                net.Fact[i] = neurons[i].Output / e_sum;
            }
        }

        // Обратный проход
        public override double[] BackwardPass(double[] error)
        {
            double[] gr_sum = new double[numofprevneurons + 1];

            // вычисление градиентных сумм выходного слоя
            for (int j = 0; j < numofprevneurons + 1; j++) // + 1 из-за порога
            {
                double sum = 0;
                for (int k = 0; k < numofneurons; k++)
                    sum += neurons[k].Weights[j] * error[k];

                gr_sum[j] = sum;
            }

            // цикл коррекции синаптических весов
            for (int i = 0; i < numofneurons; i++)
            {
                for (int n = 0; n < numofprevneurons + 1; n++)
                {
                    double deltaw;
                    if (n == 0) // Если порог
                        deltaw = momentum * lastdeltaweights[i, 0] + learningrate * error[i];
                    else deltaw = momentum * lastdeltaweights[i, n] + learningrate * neurons[i].Inputs[n - 1] * error[i];
                    
                    lastdeltaweights[i, n] = deltaw;
                    neurons[i].Weights[n] += deltaw; // коррекция весов
                }
            }

            return gr_sum;
        }
    }
}
