using Autofac;
using FluentValidation;
using System.Reflection;

namespace Carglass.TechnicalAssessment.Backend.Dtos;

/// <summary>
/// Registers application validators with the Autofac container.
/// </summary>
public class Module : Autofac.Module
{
    /// <summary>
    /// Registers the application's validators with the dependency injection container.
    /// </summary>
    /// <param name="builder">The container builder used to register components.</param>
    protected override void Load(ContainerBuilder builder)
    {
        RegisterValidators(builder);
    }

    private static void RegisterValidators(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(Assembly.GetExecutingAssembly())
        .Where(x => !x.IsAbstract && !x.IsInterface && x.Name.EndsWith("DtoValidator"))
        .AsImplementedInterfaces()
        .InstancePerDependency();
    }
}