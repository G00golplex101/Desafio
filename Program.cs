using System;

namespace Desafio {
    internal class Program {

        // Me hago mi mini maquina de estados para ordenar mejor las cosas
        private enum EstadoJuego {
            Navegacion,
            Combate,
            Item,
            Saliendo
        }

        private static EstadoJuego estadoActual;

        #region Definiciones para menu dinamicos
        // Diccionarios de descripciones por estado
        static Dictionary<int, string> DescripcionesNavegacion = new Dictionary<int, string>() {
            { 0, "Salir" },
            { 2, "Mover abajo" },
            { 4, "Mover izquierda" },
            { 6, "Mover derecha" },
            { 8, "Mover arriba" },
            { 7, "Revisar estatus" },
            { 9, "Revisar inventario" }
        };

        static Dictionary<int, string> DescripcionesCombate = new Dictionary<int, string>() {
            { 0, "Intentar huir" },
            { 3, "Datos del monstruo" },
            { 4, "Usar objeto" },
            { 5, "Atacar" },
            { 8, "Postura ataque" },
            { 2, "Postura defensa" },
            { 7, "Revisar estatus" },
            { 9, "Revisar inventario" }
        };

        static Dictionary<int, string> DescripcionesItem = new Dictionary<int, string>() {
            { 1, "Usar" },
            { 2, "Guardar" },
            { 3, "Descartar" },
            { 5, "Datos" }
        };

        public static int[] OpcionesNavegacion;
        public static int[] OpcionesItem;
        public static int[] OpcionesCombate;

        public static int[] OpcionesGratuitas;
        public static int[] OpcionesPosturaAtk;
        public static int[] OpcionesPosturaDef;

        #endregion

        static Program() {
            estadoActual = EstadoJuego.Navegacion;

            // Opciones basicas para los menu
            OpcionesNavegacion = new int[] { 2, 4, 6, 8, 0 };
            OpcionesItem = new int[] { 1, 2, 3, 5 };
            OpcionesCombate = new int[] { 2, 8, 5, 3, 4, 0 };

            // Opciones especiales
            OpcionesGratuitas = new int[] { 7, 9 };
        }


        static void Main(string[] args) {
            Console.WriteLine("Hello World");

            Mapa map = new Mapa();
            Hero hero = new Hero();
            EncuentroItem item = new EncuentroItem();
            Mob mob = new Mob();

            bool isJugando = true;
            bool huboEvento = true;
            int seleccion = -1;


            do {
                switch (estadoActual) {

                    case EstadoJuego.Navegacion:

                        // ----------------EVENTOS RANDOM----------------    
                        if (!huboEvento)
                            huboEvento = EventosRandom(hero, item, mob);

                        if (estadoActual == EstadoJuego.Navegacion) {
                            // ----------------GRAFICOS----------------
                            DisplayMapa(map, hero);

                            // ----------------INPUTS----------------
                            seleccion = MenuNavegacion(hero);

                            // ----------------PROCESAMIENTO----------------
                            if (EsAccionGratuita(seleccion)) {
                                AccionGratuita(hero, seleccion);
                            }
                            else {
                                NavegacionJugador(hero,map, seleccion);
                                huboEvento = EventosFijos(map, hero);
                            }
                            Confirmar();
                        }

                        // ----------------AFTERMATH----------------
                        break;

                    case EstadoJuego.Item:
                        // ----------------GRAFICOS----------------
                        DisplayItem(item, hero);

                        // ----------------INPUTS----------------
                        seleccion = MenuItem(hero, item);

                        // ----------------PROCESAR----------------
                        AccionItem(hero, item, seleccion);

                        // ----------------AFTERMATH----------------
                        Confirmar();
                        //estadoActual = EstadoJuego.Navegacion;
                        break;

                    case EstadoJuego.Combate:
                        // ----------------GRAFICOS----------------
                        DisplayCombate(hero, mob);

                        // ----------------INPUTS----------------
                        seleccion = MenuCombate(hero);

                        // ----------------PROCESAR----------------
                        if (seleccion == 7 || seleccion == 9) {
                            AccionGratuita(hero, seleccion);
                        }
                        else {
                            TurnoJugador(hero, mob, seleccion);

                            // ----------------AFTERMATH----------------
                            if (estadoActual == EstadoJuego.Combate)
                                TurnoMob(hero, mob);
                        }

                        Confirmar();
                        break;

                    case EstadoJuego.Saliendo:
                        Despedida();
                        isJugando = false;
                        break;
                }

            } while (isJugando);
        }

        #region DISPLAYS
        static void DisplayMapa(Mapa map, Hero hero) {
            Console.Clear();
            string grafico = map.GraficarMapa(hero);
            ImprimirMapaColor(grafico);
        }
        static void DisplayItem(EncuentroItem item, Hero hero) {
            Console.Clear();
            Console.WriteLine("======");
            Console.WriteLine($"Encontraste {item.Item}");
            Console.WriteLine("---");
            Console.WriteLine($"Heroe HP: {hero.Hp}");
            Console.WriteLine($"{hero.MostrarMochila()}");
            Console.WriteLine("======");
        }

        static void DisplayCombate(Hero hero, Mob mob) {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("\n=== COMBATE ===");
            Console.WriteLine($"Mob HP: {mob.Hp} ({mob.Dificultad})");
            Console.WriteLine($"Heroe HP: {hero.Hp}");
            Console.WriteLine("\n===============");
        }

        #endregion

        #region MENUS
        static int MenuGenerico(string titulo, int[] opcionesMenu, Dictionary<int, string> definiciones, int[] opcionesExtras = null) {
            // Combinamos todas las opciones en una sola lista
            int[] todasOpciones;

            if (opcionesExtras != null) {
                // Si hay opciones extras, las pego al principio
                todasOpciones = CombinaOpciones(opcionesExtras, opcionesMenu);
            }
            else {
                todasOpciones = opcionesMenu;
            }


            // Dibujo el menú
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine($"=== {titulo} ===");

            // Mostramos las opciones
            foreach (int op in todasOpciones) {
                // Por cada opcion que tengo, la escribo y escribo su descripcion
                if (definiciones.ContainsKey(op)) {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"[{op}] ");
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"{definiciones[op]}");
                }
                else {
                    
                    Console.WriteLine($"[{op}] Acción desconocida");
                }
            }

            Console.ResetColor();
            return ConseguirNumero(todasOpciones);
        }

        static int[] CombinaOpciones(int[] lista1, int[] lista2) {
            int i = 0;

            // Hago una lista nueva que pueda contener ambas
            int total = lista1.Length + lista2.Length;
            int[] combinadas = new int[total];


            // Copio la primera lista
            lista1.CopyTo(combinadas, i);
            // Mueve el índice al final de lista1
            i = lista1.Length;

            // Copio la segunda lista
            lista2.CopyTo(combinadas, i);

            // Devuelvo la lista completa
            return combinadas;
        }

        static int MenuNavegacion(Hero hero) {
            int seleccion;

            List<int> opcionesValidas = new List<int> { };

            opcionesValidas.AddRange(OpcionesNavegacion);

            if (hero.PosicionY == 14)
                opcionesValidas.Remove(8); // no puede subir
            if (hero.PosicionY == 0)
                opcionesValidas.Remove(2); // no puede bajar
            if (hero.PosicionX == 0)
                opcionesValidas.Remove(4); // no puede ir izquierda
            if (hero.PosicionX == 14)
                opcionesValidas.Remove(6); // no puede ir derecha


            seleccion = MenuGenerico("Navegación", opcionesValidas.ToArray(), DescripcionesNavegacion, OpcionesGratuitas);
            return seleccion;


        }

        static int MenuItem(Hero hero, EncuentroItem item) {

            int seleccion;
            List<int> opcionesValidas = new List<int> { };

            opcionesValidas.AddRange(OpcionesItem);

            seleccion = MenuGenerico("Encontraste un item!", opcionesValidas.ToArray(), DescripcionesItem);
            return seleccion;
        }

        static int MenuCombate(Hero hero) {
            int seleccion;
            List<int> opcionesValidas = new List<int> { };

            opcionesValidas.AddRange(OpcionesCombate);
            if (hero.Mano1 != "Espada")
                opcionesValidas.Remove(8);
            if (hero.Mano2 != "Escudo")
                opcionesValidas.Remove(2);



            seleccion = MenuGenerico("Combate!", opcionesValidas.ToArray(), DescripcionesCombate, OpcionesGratuitas);
            return seleccion;
        }
        #endregion
        static void AccionGratuita(Hero hero, int seleccion) {
            switch (seleccion) {
                case 7:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(hero.MostrarStatus());
                    Console.ResetColor();
                    break;

                case 9:
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine(hero.MostrarInventario());
                    Console.ResetColor();
                    break;

                default:
                    break;
            }
        }

        static bool EsAccionGratuita(int seleccion) {
            bool esGratuita = false;

            foreach (int op in OpcionesGratuitas) {
                if (seleccion == op) {
                    esGratuita = true;
                    // Rompo el foreach
                    break;
                }
            }

            return esGratuita;
        }

        #region Navegacion


        static void ImprimirMapaColor(string mapa) {
            foreach (char c in mapa) {
                switch (c) {
                    case '@':
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case '†':
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                    case '⌂':
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                }
                Console.Write(c);
            }
            Console.ResetColor();
        }

        static void Confirmar(string mensaje = "Presione enter para continuar") {
            Console.WriteLine(mensaje);
            Console.ReadLine();
            Console.Clear();
        }

        #endregion


        #region EVENTOS
        static bool EventosFijos(Mapa map, Hero hero) {
            int id = hero.IdCasilla;
            bool evento = false;

            if (id == 1 && map.EspadaVisible) {
                hero.EquiparEspada();
                map.EspadaVisible = false;
                MensajeItem("la Espada", "ataque");
                evento = true;
            }
            else if (id == 2 && map.EscudoVisible) {
                hero.EquiparEscudo();
                map.EscudoVisible = false;
                MensajeItem("el Escudo", "defensa");
                evento = true;
            }
            return evento;
        }

        static void MensajeItem(string objeto, string postura) {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"¡Encontraste {objeto}!");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Ahora puedes usar la postura de {postura}.");
            Console.ResetColor();
        }

        static bool EventosRandom(Hero hero, EncuentroItem item, Mob mob) {
            bool evento = false;

            if (item.Buscar(hero)) {
                evento = true;
                estadoActual = EstadoJuego.Item;

            }
            else if (mob.Buscar(hero)) {
                evento = true;
                InicializarCombate(hero, mob);
                estadoActual = EstadoJuego.Combate;
            }

            return evento;
        }

        #endregion


        static void NavegacionJugador(Hero hero, Mapa map, int accion) {
            string resultado = "";

            switch (accion) {
                case 0:
                    estadoActual = EstadoJuego.Saliendo;
                    break;
                case 8:
                    resultado = hero.CaminarArriba();
                    break;

                case 2:
                    resultado = hero.CaminarAbajo();
                    break;

                case 4:
                    resultado = hero.CaminarIzquierda();
                    break;

                case 6:
                    resultado = hero.CaminarDerecha();
                    break;

            }
            map.ColocarHeroe(hero);
            Console.WriteLine(resultado);

        }

        #region COMBATE

        static void InicializarCombate(Hero hero, Mob mob) {
            hero.PosturaDefensa = false;
            hero.PosturaAtaque = false;
            mob.AsignarDificultad(hero);
        }

        static void TurnoJugador(Hero hero, Mob mob, int accion) {
            DescripcionesCombate.ToArray();
            switch (accion) {
                case 5:
                    int dmg = HeroAtacaMob(mob, hero);
                    Console.WriteLine($"Atacaste al mob por {dmg} puntos");

                    if (mob.Murio())
                        GanarCombate(hero, mob);
                    break;

                case 4:
                    Console.WriteLine("Estás loco?");
                    Console.WriteLine("Ahora queres usar un item? Te están atacando!!!");
                    break;

                case 3:
                    Console.WriteLine(mob.Datos());
                    break;

                case 8:
                    hero.PosturaAtaque = true;
                    Console.WriteLine("Te preparaste para atacar");
                    break;

                case 2:
                    hero.PosturaDefensa = true;
                    Console.WriteLine("Te preparaste para defender");
                    break;


                case 0:
                    bool huiste = HuirCombate(hero);

                    if (huiste) {
                        Console.WriteLine("Lograste huir");
                        estadoActual = EstadoJuego.Navegacion;
                    }
                    else
                        Console.WriteLine("No pudiste huir");

                    break;
            }
        }

        static int HeroAtacaMob(Mob mob, Hero hero) {
            int dmg;

            if (hero.PosturaDefensa)
                dmg = hero.TurnoAtacar() / 2;
            else
                dmg = hero.TurnoAtacar();

            if (dmg < 1)
                dmg = 1;

            mob.Hurt(dmg);
            return dmg;
        }

        static void GanarCombate(Hero hero, Mob mob) {
            hero.GanarExp(3 + mob.Nivel);
            estadoActual = EstadoJuego.Navegacion;
            Console.WriteLine("Derrotaste al mostruo");
        }

        static bool HuirCombate(Hero hero) {
            bool huiste = false;
            Random rnd = new Random();
            if (rnd.Next(0, 100) < 50) {
                huiste = true;
            }

            return huiste;

        }

        static void TurnoMob(Hero hero, Mob mob) {
            int dmg;
            dmg = MobAtacaHero(hero, mob);

            if (dmg > 0) {
                Console.WriteLine($"Recibiste {dmg} puntos de daño");
                if (hero.Muerto) {
                    Console.WriteLine($"Has muerto");
                }
            }
            else if (dmg == 0) {
                Console.WriteLine($"No recibiste daño");
            }
            else {
                Console.WriteLine($"El monstruo se lastimó por  {dmg} puntos de daño mientras te defendias");
                if (mob.Murio())
                    GanarCombate(hero, mob);
            }

        }

        static int MobAtacaHero(Hero hero, Mob mob) {
            int dmg = mob.TurnoAtacar();

            if (hero.PosturaDefensa) {
                dmg -= hero.Defensa * 2;

                if (dmg < 0) {
                    mob.Hurt(-dmg);
                }
                else {
                    hero.Hurt(dmg);
                }
            }
            else {
                dmg -= hero.Defensa;

                if (dmg < 0) {
                    dmg = 1;
                }
                hero.Hurt(dmg);
            }

            return dmg;
        }
        #endregion

        #region ITEMS

        static void AccionItem(Hero hero, EncuentroItem item, int accion) {
            switch (accion) {
                case 1:
                    bool seUso = ResolverEfecto(hero, item);
                    estadoActual = EstadoJuego.Navegacion;

                    if (seUso)
                        Console.WriteLine($"Usaste {item.Item}");
                    else
                        Console.WriteLine($"No surtió efecto {item.Item}");

                    break;

                case 2: // Guardar
                    hero.GuardarItem(item.Item);
                    Console.WriteLine($"Guardaste {item.Item} en la mochila");
                    estadoActual = EstadoJuego.Navegacion;
                    break;

                case 3: // Descartar
                    Console.WriteLine($"Tiraste {item.Item} al suelo");
                    estadoActual = EstadoJuego.Navegacion;
                    break;

                case 5: // Datos
                        // Solo mostramos texto, no cambiamos de estado
                    Console.WriteLine($"Es un objeto de tipo {item.Item}");
                    Console.WriteLine("PNo hice descripciones todavia");
                    break;

            }
        }

        static bool ResolverEfecto(Hero hero, EncuentroItem item) {
            bool exito = false;

            switch (item.Item) {
                case EntidadTipo.Manzana:
                    exito = hero.ComerManzana();
                    break;

                case EntidadTipo.Pocion:
                    exito = hero.BeberPocion();
                    break;

                case EntidadTipo.PocionVenenosa:
                    exito = hero.BeberVeneno();
                    break;

                default:
                    exito = false;
                    break;
            }
            return exito;
        }
        #endregion
        static int ConseguirNumero(int[] opcionesValidas) {
            int numero = -1;
            bool isValido = false;

            while (!isValido) {
                try {
                    string input = Console.ReadLine();
                    numero = int.Parse(input);

                    if (ValidarOpciones(numero, opcionesValidas)) {
                        isValido = true;
                    }
                    else {
                        Console.WriteLine("Número invalido");
                    }
                }
                catch {

                    Console.WriteLine("No ingresaste un numero");
                }
            }

            return numero;
        }

        static bool ValidarOpciones(int numero, int[] opciones) {
            bool encontrado = false;

            foreach (int opcionValida in opciones) {
                if (numero == opcionValida) {
                    encontrado = true;
                    break;
                }
            }

            return encontrado;
        }

        static void Despedida() {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Gracias por jugar con Pepito!");
            Console.WriteLine("Presiona cualquier tecla para salir!");
            Console.ResetColor();
            Console.ReadKey();
        }

    }
}
