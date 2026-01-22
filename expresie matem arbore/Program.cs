using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace expresie_matem_arbore
{
    public class Nod
    {
        public char Info;
        public Nod st, dr;
        public Nod(char info)
        {
            Info = info;
            st = dr = null;
        }
    }


    internal class Program
    {
        static int curent = 0;
        static char[] rez = new char[15];
        static char[] expresie = { '(', '(', '3', '+', '5', '*', '4', '+', '1', ')', '-', '1', ')' };
        static void Main(string[] args)
        {
            char[] operatori = new char[15];
            int top = -1;

            for (int i = 0; i < expresie.Length; i++)
            {
                char c = expresie[i];
                if (c >= '0' && c <= '9')
                {

                    rez[curent++] = c;
                }
                else
                {
                    if (c == '+' || c == '-' || c == '*' || c == '/')

                    {
                        while (top >= 0 && (operatori[top] != '(' || operatori[top] != ')') && Prioritate(operatori[top]) >= Prioritate(c))
                        {
                            rez[curent++] = operatori[top--];
                        }

                        operatori[++top] = c;
                    }


                }

            }

            while (top >= 0)
            {
                rez[curent++] = operatori[top--];
            }

            Console.Write("Vectorul rezultat: ");
            for (int j = 0; j < curent; j++)
            {
                Console.Write(rez[j] + " ");
            }
            Console.WriteLine();
            Nod radacina = Arbore();
            Afisare(radacina);
        }

        static int Prioritate(char c)
        {
            if (c == '*' || c == '/')
                return 2;

            if (c == '+' || c == '-')
                return 1;
            return 0;
        }

        static Nod Arbore()
        {
            Nod[] stiva = new Nod[15];
            int top = -1;

            for (int i = 0; i < curent; i++)
            {
                char c = rez[i];

                if (c >= '0' && c <= '9')
                {
                    Nod nod = new Nod(c);
                    stiva[++top] = nod;
                }
                else
                {
                    if (c == '+' || c == '-' || c == '*' || c == '/')
                    {
                       
                        Nod nod = new Nod(c);
                        nod.dr = stiva[top--];
                        nod.st = stiva[top--];
                        stiva[++top] = nod;
                    }
                }
             
            }
            return stiva[top];
        }

        static void Afisare( Nod radacina)
        {
            if(radacina!= null)
            {
                if (radacina.dr != null && radacina.st != null)
                {
                    Console.WriteLine("    " + radacina.Info);
                    Console.WriteLine("  /   \\ ");
                    if (radacina.st != null)
                        Console.Write(radacina.st.Info + "      ");
                    else
                        Console.WriteLine("    ");
                    if (radacina.dr != null)
                        Console.WriteLine(radacina.dr.Info);
                    else
                        Console.WriteLine("    ");

                    Console.WriteLine("-------");

                    Afisare(radacina.dr);
                    Afisare(radacina.st);
                }
            }
            
        }
    }
}
