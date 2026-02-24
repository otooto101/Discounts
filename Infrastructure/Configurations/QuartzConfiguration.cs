using Infrastructure.BackgroundJobs;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace Infrastructure.Configurations
{
    public static class QuartzConfiguration
    {
        public static IServiceCollection AddQuartzJobs(this IServiceCollection services)
        {
            services.AddQuartz(q =>
            {
                q.RegisterJobWithTrigger<ReservationCleanupJob>(60); // 60 seconds
                q.RegisterJobWithTrigger<OfferExpirationJob>(300);   // 5 minutes
                q.RegisterJobWithTrigger<CouponExpirationJob>(600); //10 min 
            });

            services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

            return services;
        }

        private static void RegisterJobWithTrigger<T>(this IServiceCollectionQuartzConfigurator q, int intervalSeconds) where T : IJob
        {
            var jobKey = new JobKey(typeof(T).Name);
            q.AddJob<T>(opts => opts.WithIdentity(jobKey));

            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity($"{typeof(T).Name}-trigger")
                .WithSimpleSchedule(x => x
                    .WithIntervalInSeconds(intervalSeconds)
                    .RepeatForever()));
        }
    }
}
