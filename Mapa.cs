using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio {
    internal class Mapa {
        private bool espadaVisible;
        private bool escudoVisible;

        // Lista con todas las casillas
        private List<int> idCasillas;

        // Cosas hardcodeadas
        private const int TAM = 15;
        private const int EspadaId = 1;
        private const int EscudoId = 2;

        public Mapa() {

            this.espadaVisible = true;
            this.escudoVisible = true;
            
            // Llena la lista de ids
            idCasillas = Enumerable.Range(1, TAM * TAM).ToList();
            MezclaIds();
        }

        public bool EspadaVisible { 
            get { 
                return this.espadaVisible; 
            }
            set { 
                this.espadaVisible = value; 
            }
        }

        public bool EscudoVisible { 
            get { 
                return this.escudoVisible; 
            }
            set { 
                this.escudoVisible = value; 
            }
        }

        private void MezclaIds() {
            Random rnd = new Random();

            // Forma auto-magica de mezclarme la lista
            idCasillas = idCasillas.OrderBy(x => rnd.Next()).ToList();
        }

        public int ObtenerIndice(int x, int y) {
            int indice = x * TAM + y;
            return indice;
        }

        public int ObtenerId(int x, int y) {
            int indice = ObtenerIndice(x, y);
            int id = idCasillas[indice];
            return id;
        }

        #region Propiedades

        public void ColocarHeroe(Hero hero) {
            int id = ObtenerId(hero.PosicionX, hero.PosicionY);
            
            // guardamos el id en el héroe
            hero.IdCasilla = id; 
        }

        // Me da el mapa en un string
        public string GraficarMapa(Hero hero) {
            ColocarHeroe(hero);
            StringBuilder sb = new StringBuilder();

            // Mapa
            for (int y = TAM-1; y >= 0; y--) {

                for (int x = 0; x <= TAM-1; x++) {
                    
                    int id = ObtenerId(x, y);
                    //Console.WriteLine($"id:{id}, x:{x}, y:{y}");

                    char simbolo = '#'; // Nada
                    
                    if (hero.IdCasilla == id) {
                        simbolo = '@'; // héroe
                    }
                    else if (EspadaVisible && id == EspadaId) {
                        simbolo = '†';// Espada
                    }
                    else if (EscudoVisible && id == EscudoId) {
                        simbolo = '⌂'; // Escudo
                    }

                    sb.Append(simbolo + " ");
                }
                sb.AppendLine();
            }
            
            return sb.ToString();
        }

        #endregion
    }
}

