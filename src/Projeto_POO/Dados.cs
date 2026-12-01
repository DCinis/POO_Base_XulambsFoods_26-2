using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace XulambsFoods
{
    public class Dados<T>
    {
        private Dictionary<int, T> meusDados;
        private ICollection<T> dadosLista;

        public Dados()
        {
            meusDados = new Dictionary<int, T>();
        }

        public Dados(ICollection<T> lista) { 
            meusDados = new Dictionary<int, T>();
            foreach (T dado in lista)
            {
                meusDados.Add(dado.GetHashCode(), dado);
            }
            dadosLista = meusDados.Values;
        }

        public int Adicionar(T novoElemento)
        {
            if (novoElemento == null)
                throw new ArgumentNullException();
            meusDados.Add(novoElemento.GetHashCode(),novoElemento);
            dadosLista.Add(novoElemento);
            return meusDados.Count;
        }

        public T Localizar(int codigo)
        {
            T localizado = default;
            meusDados.TryGetValue(codigo, out localizado);
            //for (int i = 0; i < meusDados.Count && localizado == null; i++)
            //{
            //    T candidato = meusDados.ElementAt(i);
            //    if (candidato.GetHashCode() == codigo)
            //        localizado = candidato;
            //}
            return localizado;
        }

        public override string ToString()
        {
            return Relatorio((t) => t.ToString());
        }

        public void Atualizar(Action<T> metodo)
        {
            
            foreach (T dado in dadosLista)
            {
                metodo.Invoke(dado);
            }
        }

        public double Media(Func<T, double> funcao)
        {
            return dadosLista.Average(funcao);
        }

        public double Somar(Func<T, double> funcao) {
            return dadosLista.Sum(funcao);

            //double valor = 0d;
            //foreach(T dado in meusDados) {
            //    valor += funcao.Invoke(dado);
            //}
            //return valor;
        }

        public double filtrarESomar(Func<T, bool> condicao,
                                  Func<T, double> funcao)
        {
            return dadosLista.Where(condicao)
                             .Select(funcao)
                             .Sum();
        }
        public IEnumerable<T> Filtrar(Func<T, bool> condicao) {
            
            return dadosLista.Where(condicao);

            //LinkedList<T> filtro = new LinkedList<T>();
            //foreach (T dado in dadosLista) {
            //    if (condicao.Invoke(dado))
            //        filtro.AddLast(dado);
            //}
            //return filtro;
        }

        public string Relatorio(Func<T, string> relatorio) {
            StringBuilder sb = new StringBuilder(); ;
            foreach (T dado in dadosLista) {
                sb.AppendLine($"{relatorio.Invoke(dado)}");
            };
            return sb.ToString(); ;
        }

        public string RelatorioFiltrado(Func<T, bool> condicao, 
                                        Func<T, string> relatorio
                                        ) {
            return dadosLista.Where(condicao)
                             .Select(relatorio)
                             .Aggregate((s1, s2) => $"{s1}\t{s2}\n");

            //Dados<T> listaFiltrada = new Dados<T>(Filtrar(condicao));
            //return Relatorio(relatorio);

            //StringBuilder sb = new StringBuilder();
            //foreach (T dado in meusDados) {
            //    if (condicao.Invoke(dado)) {
            //        string pedaco = relatorio.Invoke(dado);
            //        sb.AppendLine(pedaco);
            //    }
            //}
            //return sb.ToString();
        }

        public IEnumerable<T> DadosOrdenados(Comparison<T> comparacao)
        {
            Comparer<T> comparador = Comparer<T>.Create(comparacao);

            return dadosLista.Order(comparador);
        }
        public T Maior(Comparison<T> comparacao) {
            Comparer<T> comparador = Comparer<T>.Create(comparacao);
            return dadosLista.Max(comparador);

            //T maior = dadosLista.ElementAt(0);
            //foreach (T dado in dadosLista) {
            //    if (comparacao.Invoke(dado, maior) > 0)
            //        maior = dado;
            //}
            //return maior;
        }

        
    }
}
