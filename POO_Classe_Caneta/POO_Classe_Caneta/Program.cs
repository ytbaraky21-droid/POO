using System;

namespace SimuladorCaneta
{
    public class Caneta
    {
        // Propriedades
        public string CorTinta { get; private set; }
        public double TamanhoPonta { get; private set; } // em milímetros
        public double TintaRestante { get; private set; } // em mililitros

        // Construtor
        public Caneta(string corTinta, double tamanhoPonta, double tintaInicial)
        {
            if (string.IsNullOrWhiteSpace(corTinta))
                throw new ArgumentException("A cor da tinta não pode ser vazia.");

            if (tamanhoPonta <= 0)
                throw new ArgumentException("O tamanho da ponta deve ser maior que zero.");

            if (tintaInicial < 0)
                throw new ArgumentException("A quantidade de tinta não pode ser negativa.");

            CorTinta = corTinta;
            TamanhoPonta = tamanhoPonta;
            TintaRestante = tintaInicial;
        }

        // Método para escrever
        public void Escrever(string texto)
        {
            if (string.IsNullOrEmpty(texto))
            {
                Console.WriteLine("Texto vazio. Nada foi escrito.");
                return;
            }

            double tintaNecessaria = texto.Length * 0.01; // Consumo estimado por caractere

            if (EstaVazia())
            {
                Console.WriteLine("A caneta está vazia e não pode escrever.");
                return;
            }

            if (TintaRestante < tintaNecessaria)
            {
                Console.WriteLine("Tinta insuficiente para escrever o texto completo.");
                TintaRestante = 0;
                return;
            }

            Console.WriteLine($"Escrevendo com tinta {CorTinta}: {texto}");
            TintaRestante -= tintaNecessaria;
        }

        // Método para trocar a cor da tinta
        public void TrocarCorTinta(string novaCor)
        {
            if (string.IsNullOrWhiteSpace(novaCor))
            {
                Console.WriteLine("A nova cor da tinta não pode ser vazia.");
                return;
            }

            CorTinta = novaCor;
            Console.WriteLine($"Cor da tinta trocada para {novaCor}.");
        }

        // Método para verificar se a caneta está vazia
        public bool EstaVazia()
        {
            return TintaRestante <= 0;
        }

        // Método para exibir o status da caneta
        public void MostrarStatus()
        {
            Console.WriteLine("=== Status da Caneta ===");
            Console.WriteLine($"Cor da tinta: {CorTinta}");
            Console.WriteLine($"Tamanho da ponta: {TamanhoPonta} mm");
            Console.WriteLine($"Tinta restante: {TintaRestante:F2} ml");
            Console.WriteLine($"Está vazia? {(EstaVazia() ? "Sim" : "Não")}");
            Console.WriteLine("========================");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Caneta minhaCaneta = new Caneta("Azul", 0.7, 2.0);
                minhaCaneta.MostrarStatus();

                minhaCaneta.Escrever("Olá, mundo!");
                minhaCaneta.MostrarStatus();

                minhaCaneta.TrocarCorTinta("Preta");
                minhaCaneta.Escrever("Nova cor de tinta.");
                minhaCaneta.MostrarStatus();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }

            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}