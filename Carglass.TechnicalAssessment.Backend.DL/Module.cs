using Autofac;
using System.Reflection;

namespace Carglass.TechnicalAssessment.Backend.DL;

public class Module : Autofac.Module
{
    protected override void Load(ContainerBuilder builder)
    {
        RegisterRepositories(builder);
    }

    private static void RegisterRepositories(ContainerBuilder builder)
    {
        // Los repositorios en memoria guardan su estado en la propia instancia,
        // así que deben ser singleton para que los datos persistan entre peticiones.
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
            .Where(x => !x.IsAbstract && !x.IsInterface && x.Name.EndsWith("Repository"))
            .AsImplementedInterfaces()
            .SingleInstance();
    }
}