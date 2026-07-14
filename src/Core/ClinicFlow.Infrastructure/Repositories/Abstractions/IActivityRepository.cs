using Clinic.Domain.ActivityAggregate;
using Clinic.Sdk.Server.Infrastructure.Repositories;

namespace Clinic.Infrastructure.Repositories.Abstractions;

public interface IActivityRepository : IRepository<Activity> { }