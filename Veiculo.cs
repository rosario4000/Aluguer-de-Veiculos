using System;
using System.Collections.Generic;
using System.Text;

namespace veiculo01
{
    public class Veiculo
    {
        private string matricula;
        private string marca;
        private string modelo;
        private int anoFabricacao;
        private double quilometragem;

        public Veiculo()
        {
            matricula = "";
            marca = "";
            modelo = "";
            anoFabricacao = 0;
            quilometragem = 0.0;
        }

        public Veiculo(string matricula, string marca, string modelo, int anoFabricacao, double quilometragem)
        {
            Matricula = matricula;
            Marca = marca;
            Modelo = modelo;
            AnoFabricacao = anoFabricacao;
            Quilometragem = quilometragem;
        }

        public string Matricula
        {
            get { return matricula; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("A matrícula não pode estar vazia.");
                matricula = value.Trim();
            }
        }

        public string Marca
        {
            get { return marca; }
            set { marca = value?.Trim() ?? ""; }
        }

        public string Modelo
        {
            get { return modelo; }
            set { modelo = value?.Trim() ?? ""; }
        }

        public int AnoFabricacao
        {
            get { return anoFabricacao; }
            set
            {
                if (value < 1886)
                    throw new ArgumentOutOfRangeException(nameof(AnoFabricacao), "Ano de fabricação inválido.");
                anoFabricacao = value;
            }
        }

        public double Quilometragem
        {
            get { return quilometragem; }
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Quilometragem), "Quilometragem não pode ser negativa.");
                quilometragem = value;
            }
        }

        public void ActualizarQuilometragem(double kmPercorridos)
        {
            if (kmPercorridos <= 0)
                throw new ArgumentException("Os km percorridos devem ser maiores que zero.");
            Quilometragem = Quilometragem + kmPercorridos;
        }

        public string ApresentarDados()
        {
            return
                $"Matrícula: {Matricula}\n" +
                $"Marca: {Marca}\n" +
                $"Modelo: {Modelo}\n" +
                $"Ano de Fabricação: {AnoFabricacao}\n" +
                $"Quilometragem: {Quilometragem:N1} km";
        }
    }
}
