using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace Dominio
{
    public class Sistema
    {
        //SINGLETON PASO 1: Hago privado el constructor
        private Sistema()
        {
            Precarga();
        }

        //SINGLETON PASO 2: Me creo un atributo privado y estatico de tipo Sistema llamado "instancia"
        private static Sistema _instancia;

        //SINGLETON PASO 3: 
        public static Sistema Instancia
        {
            get
            {
                if (_instancia == null) _instancia = new Sistema();
                return _instancia;
            }
        }

        private List<Usuario>   _usuarios   = new List<Usuario>();
        private List<Equipo>    _equipos    = new List<Equipo> ();
        private List<TipoGasto> _tipoGastos = new List<TipoGasto> ();
        private List<Pago>      _pagos      = new List<Pago>();
        


        private void Precarga()
        {
            //Precarga de equipos

            Equipo desarrollo = AgregarEquipo("Desarrollo");
            Equipo marketing  = AgregarEquipo("Marketing");
            Equipo rrhh       = AgregarEquipo("RRHH");
            Equipo producto   = AgregarEquipo("Producto");

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //Usuarios con contraseñas para probar login
            Usuario prueba1 = AgregarUsuario("Pru", "Eba1", "aaaa0000", desarrollo, new DateTime(2021, 1, 31), Rol.EMPLEADO);
            Usuario prueba2 = AgregarUsuario("Pru", "Eba2", "aaaa0000", marketing, new DateTime(2021, 1, 31), Rol.EMPLEADO);
            Usuario prueba3 = AgregarUsuario("Pru", "Eba3", "aaaa0000", producto, new DateTime(2021, 1, 31), Rol.EMPLEADO);
            Usuario prueba4 = AgregarUsuario("Pru", "Eba4", "aaaa0000", rrhh, new DateTime(2021, 1, 31), Rol.GERENTE);
            Usuario prueba5 = AgregarUsuario("Pru", "Eba5", "aaaa0000", desarrollo, new DateTime(2021, 1, 31), Rol.GERENTE);




            //Precarga de usuarios
            Usuario luciaFernandez  = AgregarUsuario("Lucía", "Fernández", "ClaveSegura1!", desarrollo, new DateTime(2021, 1, 31), Rol.EMPLEADO);
            Usuario martinGomez     = AgregarUsuario("Martín", "Gómez", "PassTech2022$", marketing, new DateTime(2022, 2, 15), Rol.EMPLEADO);
            Usuario sofiaRodriguez  = AgregarUsuario("Sofía", "Rodríguez", "DevPass88@", producto, new DateTime(2023, 3, 5), Rol.EMPLEADO);
            Usuario nicolasPerez    = AgregarUsuario("Nicolás", "Pérez", "RRHHadmin9#", rrhh, new DateTime(2024, 3, 28), Rol.EMPLEADO);
            Usuario valentinaLopez  = AgregarUsuario("Valentina", "López", "SecureDev7$", desarrollo, new DateTime(2022, 4, 12), Rol.EMPLEADO);
            Usuario diegoSilva      = AgregarUsuario("Diego", "Silva", "MarketingPro1@", marketing, new DateTime(2023, 4, 27), Rol.EMPLEADO);
            Usuario camilaTorres    = AgregarUsuario("Camila", "Torres", "ProductoOK9!", producto, new DateTime(2024, 5, 10), Rol.EMPLEADO);
            Usuario joaquinRuiz     = AgregarUsuario("Joaquín", "Ruiz", "RRHHTeam8$", rrhh, new DateTime(2021, 5, 29), Rol.EMPLEADO);
            Usuario gonzaloMorales  = AgregarUsuario("Gonzalo", "Morales", "RRHHPower8$", rrhh, new DateTime(2022, 11, 25), Rol.EMPLEADO);
            Usuario elenaOrtiz      = AgregarUsuario("Elena", "Ortiz", "DevFinal44#", desarrollo, new DateTime(2024, 12, 10), Rol.EMPLEADO);
            Usuario ricardoBenitez  = AgregarUsuario("Ricardo", "Benítez", "MktVision5!", marketing, new DateTime(2023, 12, 28), Rol.GERENTE);
            Usuario luzRey          = AgregarUsuario("Luz", "Rey", "LuzRey2024$", producto, new DateTime(2024, 7, 14), Rol.GERENTE);

            // nombres cortos
            Usuario anaLi       = AgregarUsuario("Ana", "Li", "AnaLi2024!", desarrollo, new DateTime(2023, 6, 3), Rol.GERENTE);
            Usuario leoRamirez  = AgregarUsuario("Leo", "Ramirez", "LeoStrong9$", marketing, new DateTime(2024, 6, 20), Rol.GERENTE);
            Usuario ianDe       = AgregarUsuario("Ian", "De", "IanDe2022#", producto, new DateTime(2021, 11, 7), Rol.GERENTE);
            Usuario elianaRo    = AgregarUsuario("Eliana", "Ro", "EliRoPass@", rrhh, new DateTime(2022, 8, 17), Rol.GERENTE);

            // casos que se repiten email
            Usuario julioMarino     = AgregarUsuario("Julio", "Marino", "JulMar88@", desarrollo, new DateTime(2021, 7, 12), Rol.EMPLEADO);
            Usuario julietaMartinez = AgregarUsuario("Julieta", "Martínez", "JulMar99!", marketing, new DateTime(2023, 9, 4), Rol.EMPLEADO);

            Usuario marceloCastro   = AgregarUsuario("Marcelo", "Castro", "MarCas2023#", producto, new DateTime(2024, 10, 9), Rol.EMPLEADO);
            Usuario marianaCasas    = AgregarUsuario("Mariana", "Casas", "MarCas2024$", rrhh, new DateTime(2022, 2, 25), Rol.EMPLEADO);
            Usuario martinCastillo  = AgregarUsuario("Martin", "Castillo", "MarCas2025$", desarrollo, new DateTime(2013, 2, 25), Rol.EMPLEADO);
            Usuario martinaCastle   = AgregarUsuario("Martina", "Castle", "MarCas2026$", marketing, new DateTime(2004, 2, 25), Rol.EMPLEADO);

            Usuario tomasPereyra    = AgregarUsuario("Tomás", "Pereyra", "TomPer22$", desarrollo, new DateTime(2022, 9, 26), Rol.EMPLEADO);
            Usuario tomePeralta     = AgregarUsuario("Tomé", "Peralta", "TomPer11!", marketing, new DateTime(2023, 10, 23), Rol.EMPLEADO);


            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //Precarga TipoGasto

            TipoGasto auto          = AgregarTipoGasto("Auto", "Incluye gastos mensuales del vehículo, combustible, mantenimiento y arreglos.");
            TipoGasto afters        = AgregarTipoGasto("Afters", "Agrupa gastos relacionados con salidas y eventos del equipo.");
            TipoGasto comida        = AgregarTipoGasto("Comida", "Comprende almuerzos, cenas y refrigerios personales o del equipo.");
            TipoGasto transporte    = AgregarTipoGasto("Transporte", "Gastos de transporte público, taxis o aplicaciones de movilidad.");
            TipoGasto oficina       = AgregarTipoGasto("Oficina", "Artículos de papelería, mobiliario y mantenimiento de oficina.");
            TipoGasto viajes        = AgregarTipoGasto("Viajes", "Gastos de viajes laborales o recreativos, incluyendo alojamiento y transporte.");
            TipoGasto tecnologia    = AgregarTipoGasto("Tecnología", "Compras o mantenimiento de equipos electrónicos, software y licencias.");
            TipoGasto internet      = AgregarTipoGasto("Internet", "Pago mensual de servicio de internet y otros servicios digitales.");
            TipoGasto servicios     = AgregarTipoGasto("Servicios", "Luz, agua, gas y otros servicios básicos.");
            TipoGasto educacion     = AgregarTipoGasto("Educación", "Cursos, capacitaciones y material educativo.");
            TipoGasto salud         = AgregarTipoGasto("Salud", "Consultas médicas, medicamentos y seguros de salud.");

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            
            // ==== PAGOS ÚNICOS ====

            AgregarPagoUnico(MetodoPago.CREDITO, tecnologia, luciaFernandez, "Compra de licencia Visual Studio", new DateTime(2024, 2, 15), 2001, 450);
            AgregarPagoUnico(MetodoPago.DEBITO, oficina, martinGomez, "Compra de cartuchos de tinta para impresora", new DateTime(2024, 3, 10), 2002, 85);
            AgregarPagoUnico(MetodoPago.EFECTIVO, comida, sofiaRodriguez, "Almuerzo con equipo de producto", new DateTime(2024, 4, 5), 2003, 60);
            AgregarPagoUnico(MetodoPago.CREDITO, transporte, nicolasPerez, "Taxi para reunión fuera de la oficina", new DateTime(2024, 1, 18), 2004, 25);
            AgregarPagoUnico(MetodoPago.DEBITO, servicios, valentinaLopez, "Pago mensual de electricidad", new DateTime(2024, 5, 2), 2005, 130);
            AgregarPagoUnico(MetodoPago.CREDITO, afters, diegoSilva, "After del equipo de marketing", new DateTime(2024, 5, 10), 2006, 180);
            AgregarPagoUnico(MetodoPago.EFECTIVO, auto, camilaTorres, "Cambio de aceite del vehículo de empresa", new DateTime(2024, 3, 22), 2007, 95);
            AgregarPagoUnico(MetodoPago.CREDITO, educacion, joaquinRuiz, "Curso online de liderazgo", new DateTime(2024, 2, 8), 2008, 150);
            AgregarPagoUnico(MetodoPago.DEBITO, internet, gonzaloMorales, "Pago mensual de internet", new DateTime(2024, 4, 25), 2009, 70);
            AgregarPagoUnico(MetodoPago.CREDITO, viajes, elenaOrtiz, "Alojamiento para evento técnico", new DateTime(2024, 6, 12), 2010, 350);
            AgregarPagoUnico(MetodoPago.EFECTIVO, oficina, ricardoBenitez, "Compra de resmas de papel", new DateTime(2024, 7, 8), 2011, 40);
            AgregarPagoUnico(MetodoPago.DEBITO, tecnologia, luzRey, "Compra de teclado inalámbrico", new DateTime(2024, 8, 4), 2012, 55);
            AgregarPagoUnico(MetodoPago.CREDITO, salud, anaLi, "Chequeo médico anual", new DateTime(2024, 3, 14), 2013, 120);
            AgregarPagoUnico(MetodoPago.EFECTIVO, comida, leoRamirez, "Reunión con cliente en cafetería", new DateTime(2024, 5, 19), 2014, 45);
            AgregarPagoUnico(MetodoPago.CREDITO, transporte, ianDe, "Viaje en ómnibus para visita de producto", new DateTime(2024, 6, 28), 2015, 30);
            AgregarPagoUnico(MetodoPago.DEBITO, tecnologia, elianaRo, "Actualización de antivirus corporativo", new DateTime(2024, 9, 3), 2016, 75);
            AgregarPagoUnico(MetodoPago.CREDITO, afters, julioMarino, "Cena post lanzamiento del sistema", new DateTime(2024, 10, 2), 2017, 200);
            AgregarPagoUnico(MetodoPago.EFECTIVO, educacion, julietaMartinez, "Charla de marketing digital", new DateTime(2024, 9, 16), 2018, 80);
            AgregarPagoUnico(MetodoPago.CREDITO, viajes, marceloCastro, "Viaje a Montevideo por reunión de producto", new DateTime(2024, 11, 5), 2019, 400);
            AgregarPagoUnico(MetodoPago.DEBITO, oficina, marianaCasas, "Compra de sillas ergonómicas", new DateTime(2024, 12, 7), 2020, 270);
            AgregarPagoUnico(MetodoPago.CREDITO, servicios, tomasPereyra, "Pago mensual de agua", new DateTime(2024, 7, 21), 2021, 60);
            AgregarPagoUnico(MetodoPago.EFECTIVO, auto, tomePeralta, "Carga de combustible", new DateTime(2024, 8, 10), 2022, 55);
            AgregarPagoUnico(MetodoPago.DEBITO, salud, gonzaloMorales, "Compra de botiquín para oficina", new DateTime(2024, 5, 30), 2023, 45);
            AgregarPagoUnico(MetodoPago.CREDITO, comida, valentinaLopez, "Almuerzo mensual del equipo", new DateTime(2024, 10, 19), 2024, 150);
            AgregarPagoUnico(MetodoPago.EFECTIVO, afters, nicolasPerez, "Brindis de fin de año", new DateTime(2024, 12, 20), 2025, 220);






            //PAGOS DEL MES
            AgregarPagoUnico(MetodoPago.CREDITO, tecnologia, prueba1, "compra Unico CREDITO prueba1", new DateTime(2025, 11, 23), 8000, 100);
            AgregarPagoUnico(MetodoPago.DEBITO, tecnologia, prueba1, "compra Unico DEBITO prueba1", new DateTime(2025, 11, 23), 8001, 100);
            AgregarPagoUnico(MetodoPago.EFECTIVO, tecnologia, prueba1, "compra Unico EFECTIVO prueba1", new DateTime(2025, 11, 23), 8002, 100);

            AgregarPagoRecurrente(MetodoPago.CREDITO, tecnologia, prueba1, "compra recurrente CREDITO prueba1", new DateTime(2024, 11, 23), new DateTime(2026, 11, 23), 100);
            AgregarPagoRecurrente(MetodoPago.CREDITO, tecnologia, prueba1, "compra recurrente CREDITO prueba1", new DateTime(2025, 11, 23), new DateTime(2026, 11, 23), 100);

            AgregarPagoRecurrente(MetodoPago.DEBITO, afters, prueba1, "compra Recurrente DEBITO prueba1", new DateTime(2024, 5, 1), null, 100);
            AgregarPagoRecurrente(MetodoPago.DEBITO, afters, prueba1, "compra Recurrente DEBITO prueba1", new DateTime(2025, 11, 23), null, 100);






            // ===== PAGOS RECURRENTES TOTALMENTE PAGADOS =====

            AgregarPagoRecurrente(MetodoPago.DEBITO, auto, luciaFernandez, "Seguro del auto anual", new DateTime(2024, 1, 1), new DateTime(2024, 12, 31), 24000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, internet, camilaTorres, "Servicio de internet mensual", new DateTime(2023, 9, 1), new DateTime(2024, 8, 31), 18000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, servicios, ianDe, "Pago de luz y agua", new DateTime(2023, 10, 1), new DateTime(2024, 9, 30), 12000);
            AgregarPagoRecurrente(MetodoPago.DEBITO, educacion, tomasPereyra, "Curso de especialización", new DateTime(2023, 11, 1), new DateTime(2024, 4, 30), 15000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, comida, marianaCasas, "Plan de viandas saludable", new DateTime(2024, 1, 1), new DateTime(2024, 6, 30), 9000);

            // ===== PAGOS RECURRENTES ACTIVOS =====
            
/*muchascuotas*/AgregarPagoRecurrente(MetodoPago.DEBITO, transporte, luciaFernandez, "Suscripción transporte mensual", new DateTime(2024, 6, 1), new DateTime(2049, 12, 31), 12000);
/*muchascuotas*/AgregarPagoRecurrente(MetodoPago.CREDITO, afters, camilaTorres, "Salidas de equipo", new DateTime(2024, 9, 1), new DateTime(2077, 8, 31), 24000);
/*pocasCuotas*/ AgregarPagoRecurrente(MetodoPago.EFECTIVO, comida, ianDe, "Almuerzos de oficina", new DateTime(2024, 5, 1), new DateTime(2026, 12, 1), 18000);
            AgregarPagoRecurrente(MetodoPago.DEBITO, oficina, tomasPereyra, "Mantenimiento de oficina", new DateTime(2024, 7, 1), new DateTime(2026, 6, 30), 15000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, viajes, marceloCastro, "Viajes laborales bimestrales", new DateTime(2024, 4, 1), new DateTime(2026, 4, 1), 36000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, salud, luciaFernandez, "Plan médico mensual", new DateTime(2024, 8, 1), new DateTime(2026, 7, 31), 20000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, tecnologia, camilaTorres, "Licencias de software anual", new DateTime(2024, 3, 1), new DateTime(2026, 2, 28), 30000);
            AgregarPagoRecurrente(MetodoPago.DEBITO, internet, marianaCasas, "Internet y streaming", new DateTime(2024, 6, 1), new DateTime(2026, 6, 1), 15000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, servicios, julietaMartinez, "Pago de gas natural", new DateTime(2024, 10, 1), new DateTime(2026, 10, 1), 10000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, auto, ianDe, "Mantenimiento preventivo", new DateTime(2024, 9, 1), new DateTime(2026, 9, 1), 18000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, comida, luciaFernandez, "Snacks y café semanal", new DateTime(2024, 5, 1), new DateTime(2026, 5, 1), 6000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, oficina, camilaTorres, "Suscripción herramientas de oficina", new DateTime(2024, 4, 1), new DateTime(2026, 3, 31), 9000);
            AgregarPagoRecurrente(MetodoPago.DEBITO, viajes, julietaMartinez, "Viajes de trabajo", new DateTime(2024, 6, 1), new DateTime(2026, 6, 1), 28000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, salud, ianDe, "Seguro médico familiar", new DateTime(2024, 2, 1), new DateTime(2026, 1, 31), 25000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, educacion, julioMarino, "Curso de idiomas", new DateTime(2024, 7, 1), new DateTime(2026, 6, 30), 12000);
            
            // ===== PAGOS RECURRENTES SIN FIN =====
            
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, transporte, luciaFernandez, "Combustible mensual", new DateTime(2024, 8, 1), null, 22000);
            AgregarPagoRecurrente(MetodoPago.DEBITO, afters, camilaTorres, "Eventos de integración", new DateTime(2024, 5, 1), null, 15000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, tecnologia, julioMarino, "Suscripción de nube", new DateTime(2024, 4, 1), null, 8000);
            AgregarPagoRecurrente(MetodoPago.EFECTIVO, servicios, julioMarino, "Pago de saneamiento", new DateTime(2024, 11, 1), null, 7000);
            AgregarPagoRecurrente(MetodoPago.CREDITO, oficina, ianDe, "Arrendamiento de local", new DateTime(2024, 3, 1), null, 48000);

            ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////




        }

        public void AgregarPagoRecurrente(MetodoPago metodoDePago, TipoGasto tipoDeGasto, Usuario usuario, string descripcion, DateTime fechaDesde, DateTime? fechaHasta, decimal montoInicial)
        {
            Recurrente nuevoPagoRecurrente = new Recurrente(metodoDePago, tipoDeGasto, usuario, descripcion, fechaDesde, fechaHasta, montoInicial);
            //nuevoPagoRecurrente.Validar();
            _pagos.Add(nuevoPagoRecurrente);
        }

        public void AgregarPagoUnico(MetodoPago metodoDePago, TipoGasto tipoDeGasto, Usuario usuario, string descripcion, DateTime fechaCompra, int nroRecibo, decimal montoInicial)
        {
            Unico nuevoPagoUnico = new Unico(metodoDePago, tipoDeGasto, usuario, descripcion, fechaCompra, nroRecibo, montoInicial);

            //nuevoPagoUnico.Validar();
            _pagos.Add(nuevoPagoUnico);
        }


        public TipoGasto AgregarTipoGasto(string nombreGasto, string descripcionGasto)
        {
            TipoGasto nuevoGasto = new TipoGasto(nombreGasto, descripcionGasto);
            nuevoGasto.Validar();
            _tipoGastos.Add(nuevoGasto);
            return nuevoGasto;
        }

        public bool TipoGastoEstaEnUso(TipoGasto tipoGasto)
        {
            foreach(Pago unPago in _pagos)
            {
                if(unPago.TipoDeGasto == tipoGasto)
                {
                    return true;
                }
            }
            return false;
        }

        public void EliminarTipoGasto(int indice)
        {
            TipoGasto tipoGasto = _tipoGastos[indice];
            
            if(TipoGastoEstaEnUso(tipoGasto))
            {
                throw new Exception($"No se puede eliminar el tipo de gasto '{tipoGasto.Nombre}' porque está siendo utilizado por uno o más pagos.");
            }

            _tipoGastos.RemoveAt(indice);
        }

        public Equipo AgregarEquipo(string nombreEquipo)
        {
            Equipo nuevoEquipo = new Equipo(nombreEquipo);
            nuevoEquipo.Validar();
            _equipos.Add(nuevoEquipo);
            return nuevoEquipo;
        }
        
        public Usuario AgregarUsuario(string nombre, string apellido, string password, Equipo equipo, DateTime fechaIngreso, Rol rol)
        {
            int agregarNumero = 0;

            //Creo el objeto Usuario
            Usuario nuevoUsuario = new Usuario(nombre, apellido, password, equipo, fechaIngreso, rol);

            //Valido sus campos
            nuevoUsuario.Validar();

            //Verifico si el mail esta repetido
            if (_usuarios.Contains(nuevoUsuario)) throw new Exception("El usuario ya existe");

            string email = nuevoUsuario.CrearEmail();
            bool repetido = VerificarExistenciaEmail(email);

            while (repetido)
            {
                int largo = nuevoUsuario.Email.Length;
                //le saco @laEmpresa.com y se lo vuelvo a agregar con el mail modificado
                nuevoUsuario.Email = $"{nuevoUsuario.Email.Substring(0, largo - 14)}{++agregarNumero}@laEmpresa.com";
                repetido = VerificarExistenciaEmail(nuevoUsuario.Email);
            }                   
            //Si todo salio bien lo agrego a la lista
            _usuarios.Add(nuevoUsuario);
            return nuevoUsuario;
        }

        public bool VerificarExistenciaEmail(string email)
        {
            bool existe = false;
            foreach (Usuario unUsuario in _usuarios)
            {
                if (unUsuario.Email == email)
                {
                    existe = true;
                }
            }
            return existe;
        }

        public List<Pago> ListarPagos()
        {
            return _pagos;
        }
        
        public List<TipoGasto> ListarTipoGasto()
        {
            return _tipoGastos;
        }
        public List<Equipo> ListarTodosLosEquipos()
        {
            return _equipos;
        }
        public List<Usuario> ListarTodosLosUsuarios()
        {
            return _usuarios;
        }

        public List<Pago> ListarPagosDelUsuario(Usuario usuario)    //modificada para la 2da parte
        {
            List<Pago> pagosDelUsuario = [];

            DateTime hoy = DateTime.Now;
            int mesActual = hoy.Month;
            int anioActual = hoy.Year;


            foreach(Pago unPago in _pagos)
            {
                if(unPago.Usuario.Email == usuario.Email)
                {
                    if (unPago is Unico pagoUnico)
                    {
                        if(pagoUnico.FechaCompra.Month == mesActual && pagoUnico.FechaCompra.Year == anioActual)
                        {
                            pagosDelUsuario.Add(unPago);
                        }
                    }

                    else if(unPago is Recurrente pagoRecurrente)
                    {
                        if(pagoRecurrente.FechaDesde.Month == mesActual && pagoRecurrente.FechaDesde.Year == anioActual)
                        {
                            pagosDelUsuario.Add(unPago);
                        }
                    }
                }
            }

            pagosDelUsuario.Sort();

            return pagosDelUsuario;
        }

        public decimal CalcularTotalGastadoEsteMes(Usuario usuario)
        {
            List<Pago> pagosDelMes = ListarPagosDelUsuario(usuario);
            decimal total = 0;
            
            foreach(Pago unPago in pagosDelMes)
            {
                total += unPago.MontoTotal;
            }
            
            return total;
        }

        public List<Pago> ListarPagosDelEquipoPorMes(Equipo equipo, int mes, int anio)
        {
            List<Pago> pagosDelEquipo = [];
            List<Usuario> usuariosDelEquipo = BuscarUsuario(equipo);
            
            DateTime primerDiaDelMes = new DateTime(anio, mes, 1);
            DateTime ultimoDiaDelMes = primerDiaDelMes.AddMonths(1).AddDays(-1);
            
            foreach(Pago unPago in _pagos)
            {
                bool perteneceAlEquipo = false;
                foreach(Usuario usuario in usuariosDelEquipo)
                {
                    if(unPago.Usuario.Email == usuario.Email)
                    {
                        perteneceAlEquipo = true;
                        break;
                    }
                }
                
                if(perteneceAlEquipo)
                {
                    if (unPago is Unico pagoUnico)
                    {
                        if(pagoUnico.FechaCompra.Month == mes && pagoUnico.FechaCompra.Year == anio)
                        {
                            pagosDelEquipo.Add(unPago);
                        }
                    }
                    else if(unPago is Recurrente pagoRecurrente)
                    {
                        bool activoEnElMes = pagoRecurrente.FechaDesde <= ultimoDiaDelMes && 
                                            (pagoRecurrente.FechaHasta == null || pagoRecurrente.FechaHasta >= primerDiaDelMes);
                        if(activoEnElMes)
                        {
                            pagosDelEquipo.Add(unPago);
                        }
                    }
                }
            }
            
            pagosDelEquipo.Sort();
            
            return pagosDelEquipo;
        }



        public Equipo BuscarEquipo(int id)
        {
            foreach (Equipo unEquipo in _equipos)
            {
                if (unEquipo.Id == id)
                {
                    return unEquipo;
                }
            }
            return null;
        }

        public List<Usuario> BuscarUsuario(Equipo equipoElegido)
        {
            List<Usuario> usuariosEncontrados = [];
            foreach(Usuario user in _usuarios)
            {
                if(user.Equipo.NombreEquipo == equipoElegido.NombreEquipo)
                {
                    usuariosEncontrados.Add(user);
                }
            }
            return usuariosEncontrados;
        }

        public Usuario BuscarUsuarioPorEmail(string email)
        {
            foreach (Usuario user in _usuarios)
            {
                if (user.Email == email)
                {
                    return user;
                }
            }
            return null;
        }

        public Usuario? VerificarUsuario(string uCorreo, string uPassword)
        {
            foreach (Usuario unUsuario in _usuarios)
            {
                if (unUsuario.Email == uCorreo && unUsuario.Password == uPassword) return unUsuario;
            }

                return null;
        }


    }
}
