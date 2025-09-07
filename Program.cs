using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace ConsoleApp1
{
    internal class Program
    {
        public class Programa
        {
            public static int quantAluno;
            public static Aluno[] aluno = new Aluno[9999];
            public static bool Passar;
            public static int salvar;
            public static bool cadastrado = false;

            [STAThread]
            public static void Main(String[] args)
            {
                
                Console.WriteLine("========================================================");
                Console.WriteLine("          Backend Saas Escolar em C# (C-Sharp)          ");
                Console.WriteLine("                      Versão 0.0.2                      ");
                Console.WriteLine("                 Powered by André Jorge                 ");
                Console.WriteLine("========================================================");
                Menu();
            }

            public static void Menu()
            {
                int opcao;
                Console.WriteLine("========================================================");
                Console.WriteLine("                  BEM VINDO(A) AO MENU                  ");
                Console.WriteLine("========================================================");
                Console.WriteLine("--------------------------------------------------------");
                Console.WriteLine("[0]>> Fechar o Programa");
                Console.WriteLine("[1]>> Cadastrar Alunos");
                Console.WriteLine("[2]>> Escrever Alunos");
                Console.WriteLine("[3]>> Salvar Alunos");
                Console.WriteLine("--------------------------------------------------------");

                Console.WriteLine(">> Digite a opção desejada: ");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 0:
                        return;
                    case 1:
                        Console.Clear();
                        cadastro();
                        break;
                    case 2:
                        Console.Clear();
                        escrever_Alunos();
                        break;
                    case 3:
                        Console.Clear();
                        SalvarDadosDeAlunos();
                        break;
                }
            }

            public static void cadastro()
            {
                cadastrado = true;
                try
                {
                    do
                    {
                        Console.WriteLine(">>Digite a quantidade de alunos: ");
                        quantAluno = int.Parse(Console.ReadLine());
                    } while (quantAluno <= 0 || quantAluno == 0);
                }
                catch (Exception e)
                {
                    Console.WriteLine("Não foi possivel digitar a quantidade de alunos (" + e + ")");
                }

                try
                {
                    Console.WriteLine("========================================================");
                    for (int i = 0; i < quantAluno; i++)
                    {
                        aluno[i] = new Aluno();
                        int indice = i + 1;
                        //Digitando o nome do aluno:
                        do
                        {
                            Console.WriteLine("--------------------------------------------------------");
                            Console.WriteLine("INDICE [" + indice + "]");
                            Console.WriteLine("Digite o nome do aluno: ");
                            aluno[i].nome = Console.ReadLine();
                        } while (aluno[i].nome == "");

                        Console.WriteLine("");

                        //Digitando a idade do aluno:
                        do
                        {
                            Console.WriteLine("Digite a idade do aluno: ");
                            aluno[i].idade = int.Parse(Console.ReadLine());
                            Console.WriteLine("--------------------------------------------------------");

                            if (aluno[i].idade < 0)
                            {
                                Console.WriteLine("<< Você não pode deixar a idade do aluno[" + indice + "] menor que 0! >>");
                            }
                            else if (aluno[i].idade > 120)
                            {
                                Console.WriteLine("<< Você não pode deixar a idade do aluno[" + indice + "] maior 120! >>");
                            }
                            else
                            {
                                Console.WriteLine("");
                            }
                        } while (aluno[i].idade < 0 || aluno[i].idade > 120);
                    }
                    Console.WriteLine("========================================================");
                }
                catch (Exception e)
                {
                    Console.WriteLine("Não foi possivel digitar o nome do aluno (" + e + ")");
                }

                Console.WriteLine("Pressione Qualquer tecla apra finalizar...");
                Console.ReadLine();
                Console.Clear();
                Menu();
            }

            public static void escrever_Alunos()
            {
                if (cadastrado == false)
                {
                    Console.WriteLine("<< Você ainda não cadastrou alunos! >>");
                    Console.WriteLine("Solução: ['Vá em cadastrar [1] no Menu!']");
                    Thread.Sleep(5000);
                    Console.WriteLine("Pressione Qualquer tecla apra finalizar...");
                    Console.ReadLine();
                    Console.Clear();
                    Menu();
                } else if (cadastrado == true)
                {
                    Console.WriteLine("========================================================");
                    Console.WriteLine("                ESCREVENDO LISTA ALUNOS                 ");
                    for (int i = 0; i < quantAluno; i++)
                    {
                        int indice = i + 1;

                        Console.WriteLine("--------------------------------------------------------");
                        Console.WriteLine("INDICE [" + indice + "]");
                        Console.WriteLine("Nome [" + aluno[i].nome + "]");
                        Console.WriteLine("Idade [" + aluno[i].idade + "]");
                        Console.WriteLine("--------------------------------------------------------");

                    }
                    Console.WriteLine("========================================================");
                }

                Console.WriteLine("Pressione Qualquer tecla apra finalizar...");
                Console.ReadLine();
                Console.Clear();
                Menu();
            }

            //Pela Inteligencia artificial (Gemini = "https://gemini.google.com/app/827ebda3d48d3884")
            public static void SalvarDadosDeAlunos()
            {
                if (!cadastrado)
                {
                    Console.WriteLine("<< Nenhum aluno cadastrado para salvar. Cadastre primeiro no menu! >>");
                    Console.WriteLine("Pressione Qualquer tecla apra finalizar...");
                    Console.ReadLine();
                    Console.Clear();
                    Menu();
                }
                else
                {
                    using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                    {
                        saveFileDialog.Filter = "Arquivo CSV (*.csv)|*.csv|Todos os arquivos (*.*)|*.*";
                        saveFileDialog.Title = "Salvar Lista de Alunos";
                        saveFileDialog.FileName = "lista_de_alunos.csv";

                        if(saveFileDialog.ShowDialog() == DialogResult.OK)
                        {
                            string caminhoArquivo = saveFileDialog.FileName;

                            try
                            {
                                using (StreamWriter escritor = new StreamWriter(caminhoArquivo))
                                {
                                    escritor.WriteLine("Nome;Idade");
                                    for(int i = 0; i < quantAluno; i++)
                                    {
                                        string linha = $"{aluno[i].nome};{aluno[i].idade}";
                                        escritor.WriteLine(linha);
                                    }
                                }
                                Console.WriteLine($"\n>> Dados dos alunos salvos com sucesso em '{caminhoArquivo}! <<");
                            }catch (Exception e)
                            {
                                Console.WriteLine($"\n !! Ocorreu um erro ao salvar o arquivo: {e.Message} !!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("\nOperação de salvamento cancelada pelo usuário.");
                        }

                        Console.WriteLine("Pressione Qualquer tecla para voltar ao menu...");
                        Console.ReadLine();
                        Console.Clear();
                        Menu();
                    }
                }
            }

            public static void SalvarDadosDeAlunos_antigo()
            {
                string caminhoArquivo = "nova_lista_de_alunos.csv";

                try
                {
                    using (StreamWriter escritor = new StreamWriter(caminhoArquivo))
                    {
                        escritor.WriteLine("Nome;Idade");

                        for (int i = 0; i < quantAluno; i++)
                        {
                            string linha = $"{aluno[i].nome};{aluno[i].idade}";
                            escritor.WriteLine(linha);
                        }
                    }

                    Console.WriteLine($"\n>> Dados dos alunos salvos com sucesso em '{caminhoArquivo}'! <<");

                }catch(Exception e)
                {
                    Console.WriteLine($"\n!! Ocorreu um erro ao salvar o arquivo: {e.Message} !!");
                }

                Console.WriteLine("Pressione Qualquer tecla apra finalizar...");
                Console.ReadLine();
                Console.Clear();
                Menu();
            }

            //De Victor...
            public static bool passar(string input)
            {
                return int.TryParse(input, out _);
            }
        }

        public class Aluno
        {
            public string nome = "";
            public int idade = 0; 
        }

    }
}