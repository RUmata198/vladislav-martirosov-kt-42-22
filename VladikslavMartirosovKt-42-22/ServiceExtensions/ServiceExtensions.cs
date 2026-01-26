using VladikslavMartirosovKt_42_22.Interfaces.DepartmentInterfaces;
using VladikslavMartirosovKt_42_22.Interfaces.DepartmentInterfaces.VladikslavMartirosovKt_42_22.Interfaces.DepartmentInterfaces;
using VladikslavMartirosovKt_42_22.Interfaces.DisciplineInterfaces;
using VladikslavMartirosovKt_42_22.Interfaces.LoadInterfaces;
using VladikslavMartirosovKt_42_22.Interfaces.TeacherInterfaces;


namespace VladikslavMartirosovKt_42_22.ServiceExtensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<ITeacherService, TeacherService>();
            services.AddScoped<IDepartmentService, DepartmentService>();
            services.AddScoped<IDisciplineService, DisciplineService>();
            services.AddScoped<ILoadService, LoadService>();
            return services;
        }
    }
}
