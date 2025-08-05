using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIOS_PILARESPOO
{
    using System;

    internal class Notificacion
    {
        public void Ejecutar()
        {
            Console.WriteLine("---- Notificación ----");
            NotificacionEmail();
            NotificacionSMS();
            NotificacionPush();
        }

        public void NotificacionEmail()
        {
            EnviarCorreoElectronico();
        }

        private void EnviarCorreoElectronico()
        {
            Console.WriteLine("Enviando correo electrónico...");
        }
}

        public void NotificacionSMS ()
        {
            EnviarSMS(); 
        }
        private void EnviarSMS()
        {
            Console.WriteLine("Enviando SMS...");
        }
        public void NotificacionPush()
        {
            EnviarNotificacionPush();
        }
        private void EnviarNotificacionPush()
        {
            Console.WriteLine("Enviando notificación push...");
        }


    }
}
