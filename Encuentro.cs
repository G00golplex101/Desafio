using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio {

    #region Clase Padre
    internal abstract class Encuentro {
        protected static Random valorRandom;
        protected const int ITEM_PROB = 15;
        protected const int MOB_PROB = 15;

        static Encuentro() {
            valorRandom = new Random();
        }

        public Random ValorRandom { 
            get { 
                return valorRandom; 
            } 
        }
        public virtual bool Buscar(Hero hero) {
            // Esto solo hace algo en los hijos nomas
            return false;
        }

        protected static int TirarDados(int dados, int caras) {
            int resultado = 0;

            for (int i = 0; i < dados; i++) {
                resultado += valorRandom.Next(1, caras);
            }

            return resultado;

        }
    }

    #endregion

    #region ITEMS
    internal class EncuentroItem : Encuentro {

        private EntidadTipo item;

        public EntidadTipo Item {
            get {
                return this.item;
            }
            set {
                this.item = value;
            }
        }

        public EncuentroItem() : base() {
            this.item = EntidadTipo.Nada;
        }

        public override bool Buscar(Hero hero) {
            bool hayItem = false;
            Item = EntidadTipo.Nada;

            int probabilidad = valorRandom.Next(1, 101);

            if (probabilidad <= ITEM_PROB) {
                hayItem = true;
                int tipo = valorRandom.Next(1, 101);

                if (tipo <= 20) {
                    Item = EntidadTipo.Pocion;
                }
                else if (tipo <= 60) {
                    Item = EntidadTipo.Manzana;
                }
                else {
                    Item = EntidadTipo.PocionVenenosa;
                }

            }

            return hayItem;
        }
    }

    #endregion

    #region MOB
    internal class Mob : Encuentro {

        private enum DificultadMob {
            Insignificante,
            Facil,
            Medio,
            Dificil
        }

        private int hp;
        private int atk;
        private int def;
        private DificultadMob lvl;


        #region Propiedades del mob
        public int Hp {
            get {
                return this.hp;
            }
            set {
                this.hp = value;
            }
        }
        public int Atk {
            get {
                return this.atk;
            }
            set {
                this.atk = value;
            }
        }

        public int Def {
            get {
                return this.def;
            }
            set {
                this.def = value;
            }
        }

        public string Dificultad {
            get {
                return this.lvl.ToString();
            }    
        }

        public int Nivel {
            get {
                return (int)this.lvl;
            }
        }

        #endregion
        public Mob() : base() {
            Hp = 10;
            Atk = 2;            
        }


        public override bool Buscar(Hero hero) {
            bool hayMob = false;
            int prob = valorRandom.Next(1, 101);

            if (prob <= MOB_PROB)
            {
                
                hayMob = true;
            }
            return hayMob;
        }

        public void AsignarDificultad(Hero hero) {
            
            lvl = (DificultadMob)Encuentro.TirarDados(1,4);

            switch (lvl) {
                case DificultadMob.Insignificante:
                    Hp = 10;
                    atk = 5;
                    def = 2;
                    break;
                    
                case DificultadMob.Facil:
                    Hp = hero.MaxHp - Encuentro.TirarDados(3,6);
                    Atk = hero.Ataque - Encuentro.TirarDados(1, 6);
                    Def = hero.Defensa - Encuentro.TirarDados(1, 6);
                    break;
                case DificultadMob.Medio:
                    Hp = hero.MaxHp;
                    Atk = hero.Ataque;
                    Def = hero.Defensa;
                    break;
                case DificultadMob.Dificil:
                    Hp = hero.MaxHp + Encuentro.TirarDados(3, 6);
                    Atk = hero.Ataque + Encuentro.TirarDados(2, 6);
                    Def = hero.Defensa + Encuentro.TirarDados(2, 6);
                    break;
            }
        }


        public int TurnoAtacar() {
            
            return Atk + Encuentro.TirarDados(1, 20);
        }

        public void Hurt(int dmg) {
            Hp -= dmg;
            if (Hp <0) 
                Hp =0;
        }

        public bool Murio() {
            return Hp == 0;
        }

        public string Datos() {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== MOB ===");
            sb.AppendLine($"HP:  {Hp}");
            sb.AppendLine($"ATK: {Atk}");
            sb.AppendLine($"DEF: {Def}");
            sb.AppendLine("===========");

            return sb.ToString();
        }
    }
    #endregion

}
