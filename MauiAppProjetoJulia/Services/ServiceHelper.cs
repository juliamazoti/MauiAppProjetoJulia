using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiAppProjetoJulia.Services
{
    public static class ServiceHelper
    {
        public static IServiceProvider Services { get; private set; }

        public static void Initialize(IServiceProvider serviceProvider)
        {
            Services = serviceProvider;
        }

        // Método genérico para obter qualquer serviço registrado
        public static T GetService<T>()
        {
            if (Services == null)
            {
                throw new InvalidOperationException("ServiceHelper não foi inicializado.");
            }
            return Services.GetService<T>();
        }
    }
}
