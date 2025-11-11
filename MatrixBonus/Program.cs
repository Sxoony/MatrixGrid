namespace MatrixBonus
{
    
    internal class Program
    {
        
        static void Main(string[] args)
        {
            int[] arrX = new int[5];
            int[] arrY = new int[5];
            int[,] arrXY = new int[5,5];
            for (int i = 0; i < 5; i++)
            {
                arrX[i] = i+1;
                arrXY[i, 0] = i+1;
                for (int j = 1; j < 5; j++)
                {
                    arrY[j] = (j+1);
                    arrXY[i, j] = (j+1);
                   
                }

            }
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++) {
                    if (j == 4)
                    {
                        Console.Write(arrXY[i, j]+"\n");
                    }
                    else
                    {
                        
                            if (j > 0 && i !=0 && i !=4)
                            {
                                Console.Write("R");
                            }
                        
                        else
                        {
                            Console.Write(arrXY[i, j]);
                        }
                    }

                   
                }
            }
           
        }
    }
}
