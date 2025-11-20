using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Desafio {
    internal class Hero {
        protected static Random valorRandom;

        static int TirarDados(int dados, int caras) {
            int resultado = 0;

            for (int i = 0; i < dados; i++) {
                resultado += valorRandom.Next(1, caras);
            }

            return resultado;

        }

        public Random ValorRandom {
            get {
                return valorRandom;
            }
        }

        // Navegación
        private int posicionX;
        private int posicionY;
        private int idCasilla;

        private int hp;
        private int nivel;
        private int exp;

        private int maxHp;
        private int ataque;
        private int defensa;

        // Cosas del combate
        private bool posturaDefensa;
        private bool posturaAtaque;

        // Inventario
        private string mano1;
        private string mano2;
        private List<EntidadTipo> mochila = new List<EntidadTipo>();


        // Cosas estaticas
        private static int contadorHeroes;
        private static int maxHpNormal;




        #region Propiedades personaje
        public int Hp {
            get {
                return this.hp;
            }
            set {
                if (value < 0) {
                    this.hp = 0;
                }
                else if (value > MaxHp) {
                    this.hp = MaxHp;
                }
                else {
                    this.hp = value;
                }
            }
        }

        public int MaxHp {
            get {
                return this.maxHp;
            }
            set {
                if (value < 1) {
                    this.maxHp = 1;
                }
                else {
                    this.maxHp = value;
                }
            }
        }

        public int Nivel {
            get {
                return this.nivel;
            }
            set {
                this.nivel = value;
            }
        }
        public int Exp {
            get {
                return this.exp;
            }
            set {
                this.exp = value;
            }
        }

        public int Ataque {
            get {
                return this.ataque;
            }
            set {
                if (value >= 0) {
                    this.ataque = value;
                }
            }
        }

        public int Defensa {
            get {
                return this.defensa;
            }
            set {
                if (value >= 0) {
                    this.defensa = value;
                }
            }
        }

        public bool PosturaDefensa {
            get {
                return this.posturaDefensa;
            }
            set {
                    this.posturaDefensa = value;
                if (this.posturaDefensa == true) {
                    PosturaAtaque = false;
                }
            }
        }

        public bool PosturaAtaque {
            get {
                return this.posturaAtaque;
            }
            set {
                this.posturaAtaque = value;
                if (this.posturaAtaque == true) {
                    PosturaDefensa = false;
                }
            }
        }

        #endregion

        #region Propiedades Navegacion

        public int PosicionX {
            get {
                return this.posicionX;
            }
            set {
                this.posicionX = value;
            }
        }

        public int PosicionY {
            get {
                return this.posicionY;
            }
            set {
                this.posicionY = value;
            }
        }

        public int IdCasilla {
            get {
                return idCasilla;
            }
            set {
                idCasilla = value;
            }
        }

        #endregion

        #region Propiedades Inventario

        public string Mano1 {
            get {
                return this.mano1;
            }
            set {
                this.mano1 = value;
            }
        }

        public string Mano2 {
            get {
                return this.mano2;
            }
            set {
                this.mano2 = value;
            }
        }

        public List<EntidadTipo> Mochila {
            get {
                return mochila;
            }
            set {
                mochila = value;
            }
        }


        #endregion

        #region ITEMS

        /// <summary>
        /// Aplica el efecto del item sobre el heroe
        /// Devuelve true si el item tuvo efecto
        /// </summary>
        public bool UsarItem(EntidadTipo item) {
            bool exito = false;

            switch (item) {

                case EntidadTipo.Manzana:
                    exito = ComerManzana();
                    break;

                case EntidadTipo.Pocion:
                    exito = Heal(10);
                    break;

                case EntidadTipo.PocionVenenosa:
                    Hurt(30);
                    exito = true;
                    break;

                case EntidadTipo.Nada:
                    exito = false;
                    break;
            }
            return exito;
        }
        public bool ComerManzana() {
            return Heal(5);
        }

        public bool BeberPocion() {
            return Heal("MUCHO");
        }

        public bool BeberVeneno() {
            Hurt(30);
            return true;
        }
        /// <summary>
        /// Guarda un item en la mochila
        /// </summary>
        public void GuardarItem(EntidadTipo item) {
            if (item != EntidadTipo.Nada) {
                Mochila.Add(item);
            }
        }

        /// <summary>
        /// Usa un item de la mochila a partir de su posicion
        /// </summary>
        public bool UsarDeMochila(int posicion) {
            bool resultado = false;

            if (posicion >= 0 && posicion < Mochila.Count) {
                EntidadTipo item = Mochila[posicion];
                bool aplicado = UsarItem(item);

                if (aplicado)
                    Mochila.RemoveAt(posicion);

                resultado = aplicado;
            }

            return resultado;
        }


        /// <summary>
        /// Elimina un item de la mochila a partir de su posicion
        /// </summary>
        public bool TirarDeMochila(int posicion) {
            bool resultado = false;

            if (posicion >= 0 && posicion < Mochila.Count) {
                Mochila.RemoveAt(posicion);
                resultado = true;
            }

            return resultado;
        }


        /// <summary>
        /// Traduce el enum a nombre legible
        /// </summary>
        public string NombreItem(EntidadTipo item) {
            string resultado = "Nada";

            switch (item) {
                case EntidadTipo.Manzana:
                    resultado = "Manzana";
                    break;

                case EntidadTipo.Pocion:
                    resultado = "Pocion";
                    break;

                case EntidadTipo.PocionVenenosa:
                    // Cuando agregue las clases seria mejor que solo el druida pueda ver si es una pocion venenosa
                    resultado = "Pocion Venenosa";
                    break;
            }

            return resultado;
        }

        /// <summary>
        /// Devuelve una lista legible de los items de la mochila
        /// </summary>
        public string MostrarMochila() {
            string inventario = "";

            if (Mochila.Count == 0) {
                inventario = "Mochila vacia";
            }
            else {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=== MOCHILA ===");

                for (int i = 0; i < Mochila.Count; i++) {
                    sb.AppendLine($"{i + 1}. {NombreItem(Mochila[i])}");
                }

                inventario = sb.ToString();
            }

            return inventario;
        }


        #endregion



        #region Metodos



        /* Metodos para el combate*/

        /// <summary>
        /// Metodo que le hace daño al heroe
        /// </summary>
        /// <param name="daño">Cantidad de daño recibido</param>
        /// <returns>
        /// <c>true</c> si el heroe muere,
        /// <c>false</c> si sigue vivo
        /// </returns>
        public bool Hurt(int dmg) {
            Hp -= dmg;

            return Hp == 0;
        }

        public int TurnoAtacar() {
            return PoderAtaque + Hero.TirarDados(1,20);
        }


        public string CaminarArriba() {
            if (PosicionY < 14)
                PosicionY++;
            return "Caminaste hacia arriba";
        }

        public string CaminarAbajo() {
            if (PosicionY > 0)
                PosicionY--;
            return "Caminaste hacia abajo";
        }

        public string CaminarIzquierda() {
            if (PosicionX > 0)
                PosicionX--;
            return "Caminaste a la izquierda";
        }

        public string CaminarDerecha() {
            if (PosicionX < 14)
                PosicionX++;
            return "Caminaste a la derecha";
        }


        public string Equipar(EntidadTipo cosa) {
            string mensaje;

            switch (cosa) {
                //case EntidadTipo.Lanza:
                //    EquiparLanza();
                //    mensaje = "Te equipaste la lanza";
                //    break;
                case EntidadTipo.Espada:
                    EquiparEspada();
                    mensaje = "Te equipaste la espada";
                    break;
                case EntidadTipo.Escudo:
                    EquiparEscudo();
                    mensaje = "Te equipaste el escudo";
                    break;
                default:
                    mensaje = "error!!";
                    break;
            }

            return mensaje;

        }


        public void EquiparEscudo() {
            Mano2 = "Escudo";
            Defensa += 5;
        }
        public void EquiparEspada() {
            Mano1 = "Espada";
            Ataque += 5;
            Defensa += 1;
        }

        /// <summary>
        /// Agrega experiencia y determina si el personaje sube de nivel
        /// </summary>
        /// <param name="cantidad">La experiencia ganada.</param>
        /// <returns>True si sube al menos un nivel, false en caso contrario.</returns>
        public void GanarExp(int dados) {
            int cantidad = Hero.TirarDados(dados, 6);
            Exp += cantidad;
            
            int expNecesaria = Nivel * 5;

            // Bucle para poder subir mas de un lvl 
            while (Exp >= expNecesaria) {
                Exp -= expNecesaria;
                SubirNivel();

                
                expNecesaria = Nivel * 5;
            }
        }

        public void SubirNivel() {
            Ataque+= Hero.TirarDados(1,4);
            Defensa+= Hero.TirarDados(1, 4);
            MaxHp += Hero.TirarDados(1, 6);
            Hp+= Hero.TirarDados(1, 20);
            Nivel++;

        }

        public string MostrarStatus() {
            string mensaje;


            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== Estado ===");
            sb.Append($"HP = {Hp}\n");
            sb.Append($"EXP = ({(this.Exp * 100) / (Nivel * 5)})%\n");
            sb.Append($"Nivel = {Nivel}\n");
            sb.Append($"Ataque = {Ataque}\n");
            sb.Append($"Defensa = {Defensa}\n");
            sb.Append($"Estado de animo: {EstadoAnimo}\n");

            
            mensaje = sb.ToString();
            return mensaje;
        }

        public string MostrarInventario() {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== Inventario de Pepito ===");
            sb.AppendLine($"Mano 1: {Mano1}");
            sb.AppendLine($"Mano 2: {Mano2}");
            sb.AppendLine("Mochila:");

            if (mochila.Count == 0) {
                sb.AppendLine("  (vacia)");
            }
            else {
                foreach (var item in mochila) {
                    sb.AppendLine($"  - {item}");
                }
            }

            return sb.ToString();
        }

        #endregion

        // Propiedad autoreferenciada
        public string EstadoAnimo {
            get {
                string estado;
                int porcentajeVida = (Hp * 100) / MaxHp;

                if (porcentajeVida == 0) {
                    estado = "MUERTO";
                }
                else if (porcentajeVida < 30) {
                    estado = "Casi matado";
                }
                else if (porcentajeVida < 50) {
                    estado = "Herido";
                }
                else if (porcentajeVida < 70) {
                    estado = "Bien";
                }
                else if (porcentajeVida < 95) {
                    estado = "Muy bien";
                }
                else {
                    estado = "Regio";
                }

                return estado;
            }
        }

        //Propiedad autocaculada
        public int PoderAtaque {
            get {
                return (Ataque + Nivel);
            }
        }

        public bool Muerto {
            get {
                return Hp == 0;
            }
        }

        public bool CompararHeroes(Hero hero) {
            bool isMayorNivel = false;

            if (hero.Nivel > Nivel) {
                isMayorNivel = true;
            }

            return isMayorNivel;
        }


        #region Estatica
        static Hero() {
            contadorHeroes = 0;
            maxHpNormal = 50;
            valorRandom = new Random();
        }

        /// <summary>
        /// Compara dos heroes segun su nivel
        /// </summary>
        /// <param name="hero1"> Primer hero a comparar </param>
        /// <param name="hero2"> Segundo hero a comparar </param>
        /// <returns>
        /// 0 si ambos tienen el mismo nivel
        /// 1 si hero1 es mayor que hero2
        /// -1 si es menor
        /// </returns>
        public static int CompararHeroesEstatico(Hero hero1, Hero hero2) {
            int unoEsMayor = 1;

            if (hero2.Nivel > hero1.Nivel) {
                unoEsMayor = -1;
            }
            else if (hero2.Nivel == hero1.Nivel) {
                unoEsMayor = 0;
            }

            return unoEsMayor;
        }

        // La anterior la hice para cumplir con la tarea nomás
        // Agrego esta porque creo que puede ser util
        /// <summary>
        /// Compara 2 heroes y devuelve el nivel de peligro
        /// </summary>
        /// <param name="hero1"> Referencia </param>
        /// <param name="hero2"> Heroe con el que se compara </param>
        /// <returns> Descripcion del nivel de peligro </returns>
        public static string NivelDePeligro(Hero hero1, Hero hero2) {
            string peligro = "Desconocido";

            int diferencia = hero2.Nivel - hero1.Nivel;

            if (diferencia <= -3) {
                peligro = "Insignificante";
            }
            else if (diferencia < 0) {
                peligro = "Facil";
            }
            else if (diferencia == 0) {
                peligro = "Parejo";
            }
            else if (diferencia <= 2) {
                peligro = "Peligroso";
            }
            else {
                peligro = "Mortal";
            }

            return peligro;
        }

        public static int ContadorHeroes {
            get {
                return contadorHeroes;
            }
        }

        #endregion

        #region Sobrecargas de contructores

        public Hero() {
            MaxHp = Hero.maxHpNormal;
            Hp = 40;
            Nivel = 1;
            Exp = 0;
            PosicionX = 0;
            PosicionY = 0;
            this.mano1 = "Mano";
            this.mano2 = "Mano";


            Ataque = 70;
            Defensa = 2;
            IdCasilla = 0;

            Hero.contadorHeroes++;
        }

        // Constructor con HP (Sobrecarga 1)
        public Hero(int hp) : this() {
            Hp = hp;
        }

        // Constructor con HP y Nivel (Sobrecarga 2)
        public Hero(int hp, int nivel) : this(hp) {
            Nivel = nivel;
        }

        // Constructor con HP, Nivel y Ataque (Sobrecarga 3)
        public Hero(int hp, int nivel, int ataque) : this(hp, nivel) {
            Ataque = ataque;
        }

        // Constructor con HP, Nivel, Ataque y Defensa (Sobrecarga 4)
        public Hero(int hp, int nivel, int ataque, int defensa) : this(hp, nivel, ataque) {
            Defensa = defensa;
        }

        // Constructor con todos los parámetros  (Sobrecarga 5)
        public Hero(int hp, int nivel, int ataque, int defensa, string inventario1, string inventario2) : this(hp, nivel, ataque, defensa) {
            mano1 = inventario1;
            mano2 = inventario2;
        }

        // Constructor de copia (Sobrecarga 6)
        public Hero(Hero otro) : this(otro.Hp, otro.Nivel, otro.Ataque, otro.Defensa, otro.Mano1, otro.Mano2) {
            PosicionX = otro.PosicionX;
            PosicionY = otro.PosicionY;
            IdCasilla = otro.IdCasilla;
        }


        #endregion

        #region Sobrecarga de metodo

        // Metodo

        /// <summary>
        /// Cura al heroe
        /// </summary>
        /// <param name="cantidad">Cantidad de vida a recuperar</param>
        /// <returns>
        /// <c>true</c> si curó  
        /// <c>false</c> si no curó
        /// </returns>
        public bool Heal(int cantidad) {
            bool isCurado = false;

            if (Hp != 0) {
                int hpAntes = Hp;
                Hp += cantidad;
                isCurado = Hp > hpAntes;
            }


            return isCurado;
        }

        /// <summary>
        /// Cura al héroe un porcentaje predefinido de su vida máxima,
        /// según la palabra clave recibida.
        /// </summary>
        /// <param name="tipo">
        /// Palabra que define la cantidad a curar:
        /// <list type="bullet">
        /// <item><description><c>POCO</c> = 10%</description></item>
        /// <item><description><c>ALGO</c> = 25%</description></item>
        /// <item><description><c>MEDIO</c> = 50%</description></item>
        /// <item><description><c>MUCHO</c> = 75%</description></item>
        /// <item><description><c>FULL</c> = 100%</description></item>
        /// </list>
        /// </param>
        /// <returns>
        /// <c>true</c> si curó vida;
        /// <c>false</c> si no curó nada (por valor inválido o ya tenía el máximo).
        /// </returns>
        public bool Heal(string tipo) {
            int cantidad = 0;


            string t = tipo.ToUpper();

            switch (t) {
                case "POCO":
                    cantidad = (int)(MaxHp * 0.1f);
                    break;

                case "ALGO":
                    cantidad = (int)(MaxHp * 0.25f);
                    break;

                case "MEDIO":
                    cantidad = (int)(MaxHp * 0.5f);
                    break;

                case "MUCHO":
                    cantidad = (int)(MaxHp * 0.75f);
                    break;

                case "FULL":
                    cantidad = MaxHp;
                    break;

                default:
                    cantidad = 0;
                    break;
            }


            return Heal(cantidad);
        }


        /// <summary>
        /// Cura a otro heroe una cantidad fija
        /// </summary>
        /// <param name="hero">El heroe a curar</param>
        /// <param name="cantidad">Cantidad de vida</param>
        /// <returns>
        /// <c>true</c> si curó al heroe,
        /// <c>false</c> si no curó
        /// </returns>
        public bool Heal(Hero hero, int cantidad) {
            return hero.Heal(cantidad);
        }

        #endregion
    }
}